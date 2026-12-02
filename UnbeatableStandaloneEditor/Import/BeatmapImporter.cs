using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using osu.Framework.Logging;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Formats;
using osu.Game.Configuration;
using osu.Game.IO;
using osu.Game.IO.Archives;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.UMania;
using osu.Game.Rulesets.UMania.Beatmaps;
using osu.Game.Rulesets.UMania.Edit.Blueprints;
using osu.Game.Screens.Edit.Setup;
using osu.Game.Storyboards;

namespace UnbeatableStandaloneEditor.Import;

public class BeatmapImporter
{

    //public static OsuConfigManager config;
    //public static bool ShouldTestOffset => config.Get<bool>(OsuSetting.EditorImportInverseOffsetOption);
    //public static int offsetMs = 0;

    public static bool ImportBeatmap(string filePath, BeatmapManager beatmapManager /*OsuConfigManager config*/)
    {
        try
        {
            //BeatmapImporter.offsetMs = 0;
            //BeatmapImporter.config = config;

            if (filePath.EndsWith(".txt") || filePath.EndsWith(".osu"))
            {
                var archiveReader = new SingleFileArchiveReader(new List<string>() { filePath });
                Logger.Log(string.Join(",", archiveReader.Filenames));
                beatmapManager.Import(new BeatmapSetInfo(), archiveReader);
            }
            else if (filePath.EndsWith(".zip"))
            {
                var archiveReader = new ProxyArchiveReader(filePath);
                Logger.Log(string.Join(",", archiveReader.Filenames));

                beatmapManager.Import(new BeatmapSetInfo(), archiveReader);
            }


            return true;
        }
        catch (Exception ex)
        {
            Logger.Log($"Error importing beatmap: {ex.Message}");
            return false;
        }
    }

    // Simply take in a stream, re-encode the beatmap, and put it in a new stream
    public static Stream ModifyBeatmap(Stream stream)
    {
        Beatmap? beatmap;

        // Copy the stream, but replace "Mode: 3" with "Mode: 5"
        var tempStream = new MemoryStream();
        using (var tempReader = new StreamReader(stream, leaveOpen: true))
        using (var tempWriter = new StreamWriter(tempStream, leaveOpen: true))
        {
            string line;
            while ((line = tempReader.ReadLine()) != null)
            {
                if (line.StartsWith("Mode:"))
                {
                    line = "Mode: 5";
                }
                tempWriter.WriteLine(line);
            }
            tempWriter.Flush();
        }

        var beatmapStream = new MemoryStream(tempStream.ToArray());
        var storyboardStream = new MemoryStream(tempStream.ToArray());


        using (var reader = new LineBufferedReader(beatmapStream))
        {
            var decoder = new LegacyBeatmapDecoder();
            beatmap = decoder.Decode(reader);
        }

        if (beatmap == null)
        {
            Logger.Log($"Failed to decode beatmap from stream");
            return tempStream;
        }

        Storyboard storyboard;

        using (var reader2 = new LineBufferedReader(storyboardStream))
        {
            var storyboardDecoder = Decoder.GetDecoder<Storyboard>(reader2);
            storyboard = storyboardDecoder.Decode(reader2);
            Logger.Log("Is storyboard null: " + (storyboard == null));
        }

        beatmap.BeatmapInfo.Ruleset = UbRuleset.GetRulesetInfo();

        // Ensure the beatmap metadata references the cover image.
        beatmap.Metadata.BackgroundFile = "cover.png";

        if (beatmap.Metadata.PreviewTime < 1000)
        {
            beatmap.Metadata.PreviewTime *= 1000;
        }

        if (storyboard != null)
            storyboard.BeatmapInfo.Metadata.BackgroundFile = beatmap.Metadata.BackgroundFile;

        var difficulty = beatmap.BeatmapInfo.DifficultyName;

        if (Enum.TryParse(difficulty, ignoreCase: true, out MetadataSection.DifficultySlot slot))
        {
            beatmap.Metadata.Source = slot.ToString();
        }

        var converter = new ManiaBeatmapConverter(beatmap, new UManiaRuleset());

        var converted = converter.Convert();

        reverseExportTransformations(converted);

        PassBeatmapConverter passConverter = new PassBeatmapConverter(converted, converted.BeatmapInfo.Ruleset.CreateInstance(), false, -beatmap.ExportOffset);

        var pass = passConverter.ConvertBeatmap(converted, CancellationToken.None);

        var encoder = new LegacyBeatmapEncoder(pass, null, storyboard);
        var outputStream = new MemoryStream();
        using (var textWriter = new StreamWriter(outputStream, leaveOpen: true))
        {
            encoder.Encode(textWriter);
            textWriter.Flush();
        }
        outputStream.Position = 0;

        return outputStream;
    }

    // osu!lazer exports beatmaps with X 512, unbeatable only recognizes 511
    private static void reverseExportTransformations(IBeatmap beatmap)
    {
        bool isUMania = beatmap.BeatmapInfo.Ruleset.OnlineID == 5 || beatmap.BeatmapInfo.Ruleset.OnlineID == 3;

        foreach (var hitObject in beatmap.HitObjects)
        {
            reverseSampleBanks(hitObject);

            if (isUMania && hitObject is IHasPosition positionedObject)
            {
                if (positionedObject.X == 511)
                {
                    positionedObject.X = 512;
                    //Logger.Log($"Converted position 511 to 512 for hitobject at {hitObject.StartTime}ms");
                }
            }
        }

        //Logger.Log($"Reversed export transformations for {beatmap.HitObjects.Count} hitobjects");
    }

    private static void reverseSampleBanks(HitObject hitObject)
    {
        if (hitObject.Samples == null || hitObject.Samples.Count == 0)
            return;

        var noteBuilder = new UbNoteBuilder(hitObject);

        if (!string.IsNullOrEmpty(noteBuilder.GetFileHitSampleData()))
        {
            if (noteBuilder.HasSample(HitSampleInfo.HIT_FINISH))
                return;
        }

        //Logger.Log("Main bank: " + noteBuilder.GetMainSample().Bank + " | " + noteBuilder.GetAdditionSample().Bank);

        var mainBank = noteBuilder.GetMainSample().Bank;

        var corrected = fromLegacySampleBank(mainBank);

        if (mainBank != corrected)
        {
            noteBuilder.ApplyMainBank(corrected);
            //Logger.Log($"-> Converted main bank from {mainBank} to {corrected}");
        }

        for (int i = 0; i < hitObject.Samples.Count; i++)
        {
            hitObject.Samples[i] = hitObject.Samples[i].With(newVolume: 100);
        }


    }

    private static string fromLegacySampleBank(string? bank)
    {
        return bank?.ToLowerInvariant() switch
        {
            HitSampleInfo.BANK_NORMAL => HitSampleInfo.BANK_SOFT,
            HitSampleInfo.BANK_DRUM => HitSampleInfo.BANK_DRUM,
            HitSampleInfo.BANK_SOFT => HitSampleInfo.BANK_SOFT,
            _ => HitSampleInfo.BANK_NORMAL,
        };
    }
}
