using System.CommandLine;
using Melodroid_3.Input;
using Melodroid_3.Music;
using Melodroid_3.Output;
using Spectre.Console;

namespace Melodroid_3;

class Program
{
    static int Main(string[] args)
    {
        var maxSizeOption = new Option<int>("--max-size")
        {
            Description = "Maximum allowed numerator or denominator.",
            DefaultValueFactory = _ => 24,
        };
        var maxPrimeOption = new Option<int>("--max-prime")
        {
            Description = "Largest prime allowed in numerator or denominator factorisation.",
            DefaultValueFactory = _ => 5,
        };

        var goodFractionsCommand = new Command(
            "good-fractions",
            "Enumerate coprime p/q in [1, 2) where both p and q are maxPrime-smooth and ≤ maxSize.");
        goodFractionsCommand.Add(maxSizeOption);
        goodFractionsCommand.Add(maxPrimeOption);
        goodFractionsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            FractionTableRenderer.Render(fractions);
            return 0;
        });

        var maxLcmOption = new Option<int>("--max-lcm")
        {
            Description = "Highest LCM (wave pattern length) to compute families for.",
            DefaultValueFactory = _ => 24,
        };

        var lcmFamiliesCommand = new Command(
            "lcm-families",
            "For each L ∈ [1, maxLcm], list the max-sized good-fraction subset whose denominators have LCM exactly L.");
        lcmFamiliesCommand.Add(maxSizeOption);
        lcmFamiliesCommand.Add(maxPrimeOption);
        lcmFamiliesCommand.Add(maxLcmOption);
        lcmFamiliesCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }
            if (maxLcm < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            LcmFamilyTableRenderer.Render(families);
            return 0;
        });

        var binOverlapsCommand = new Command(
            "bin-overlaps",
            "For each adjacent pair of good fractions (with octave-wrap to 2/1), print the bin radius c at which their JND clusters first overlap.");
        binOverlapsCommand.Add(maxSizeOption);
        binOverlapsCommand.Add(maxPrimeOption);
        binOverlapsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var overlaps = BinOverlaps.Compute(fractions);
            BinOverlapTableRenderer.Render(overlaps);
            return 0;
        });

        var ratiosOption = new Option<double[]>("--ratios")
        {
            Description = "Input ratios on [1, 2), space-separated (e.g. --ratios 1.0 1.25 1.5).",
            Required = true,
            AllowMultipleArgumentsPerToken = true,
        };
        var sweepStepOption = new Option<double>("--sweep-step")
        {
            Description = "Unitless ratio increment for the reference sweep across [1, 2).",
            DefaultValueFactory = _ => 0.001,
        };
        var binRadiusOption = new Option<double>("--bin-radius")
        {
            Description = "Bin radius as a decimal ratio (default ≈ 1/161, the unambiguous threshold).",
            DefaultValueFactory = _ => 1.0 / 161.0,
        };
        var onlyFullMatchesOption = new Option<bool>("--only-full-matches")
        {
            Description = "Show only rows where every input ratio fell into at least one good-fraction bin. Includes ambiguous-overlap rows (highlighted yellow, marked ?) — they are full matches with an undefined LCM.",
            DefaultValueFactory = _ => false,
        };
        var onlyCenteredFullMatchesOption = new Option<bool>("--only-centered-full-matches")
        {
            Description = "Show only the centered (smallest worst-cell |distance|) step of each contiguous all-binned block. Ambiguous-overlap rows participate in blocks alongside strict full matches. Takes precedence over --only-full-matches.",
            DefaultValueFactory = _ => false,
        };

        var octaveSweepCommand = new Command(
            "octave-sweep",
            "Sweep a reference ratio across [1, 2) and bin renormalized input ratios against good fractions; strict full matches are highlighted green, ambiguous-overlap rows yellow. Use --only-full-matches to keep rows where every input was binned (strict + ambiguous), or --only-centered-full-matches for one row per contiguous all-binned block.");
        octaveSweepCommand.Add(maxSizeOption);
        octaveSweepCommand.Add(maxPrimeOption);
        octaveSweepCommand.Add(ratiosOption);
        octaveSweepCommand.Add(sweepStepOption);
        octaveSweepCommand.Add(binRadiusOption);
        octaveSweepCommand.Add(onlyFullMatchesOption);
        octaveSweepCommand.Add(onlyCenteredFullMatchesOption);
        octaveSweepCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var ratios = parse.GetValue(ratiosOption) ?? Array.Empty<double>();
            var sweepStep = parse.GetValue(sweepStepOption);
            var binRadius = parse.GetValue(binRadiusOption);
            var onlyFullMatches = parse.GetValue(onlyFullMatchesOption);
            var onlyCenteredFullMatches = parse.GetValue(onlyCenteredFullMatchesOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }
            if (ratios.Length == 0)
            {
                AnsiConsole.MarkupLine("[red]--ratios must contain at least one value.[/]");
                return 1;
            }
            foreach (var r in ratios)
            {
                if (!(r >= 1.0 && r < 2.0))
                {
                    AnsiConsole.MarkupLine($"[red]--ratios value {r} is outside [[1, 2).[/]");
                    return 1;
                }
            }
            if (!(sweepStep > 0.0 && sweepStep < 1.0))
            {
                AnsiConsole.MarkupLine("[red]--sweep-step must be in (0, 1).[/]");
                return 1;
            }
            if (!(binRadius > 0.0 && binRadius < 1.0))
            {
                AnsiConsole.MarkupLine("[red]--bin-radius must be in (0, 1).[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var rows = OctaveSweep.Compute(ratios, fractions, sweepStep, binRadius);
            OctaveSweepTableRenderer.Render(rows, fractions, ratios, binRadius, onlyFullMatches, onlyCenteredFullMatches);
            return 0;
        });

        var cutoffsMaxKOption = new Option<int>("--max-k")
        {
            Description = "Largest k to list. Each row is the worst-case multiplicative error c_k for that k-tet keyboard against the good fractions.",
            DefaultValueFactory = _ => 50,
        };
        var onlyStrictlyImprovingOption = new Option<bool>("--only-strictly-improving")
        {
            Description = "Show only rows where c_k strictly improves over every smaller k (the green-highlighted rows).",
            DefaultValueFactory = _ => false,
        };

        var ktetCutoffsCommand = new Command(
            "ktet-cutoffs",
            "For each k in [1, --max-k], report the exact bin radius c_k at which k-tet first covers every good fraction, the limiting good fraction g_k* (argmax of distance), and the nearest k-tet key to g_k*. Green rows mark active k's — those where c_k strictly improves over every smaller k. Use --only-strictly-improving to keep only those rows.");
        ktetCutoffsCommand.Add(maxSizeOption);
        ktetCutoffsCommand.Add(maxPrimeOption);
        ktetCutoffsCommand.Add(cutoffsMaxKOption);
        ktetCutoffsCommand.Add(onlyStrictlyImprovingOption);
        ktetCutoffsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxK = parse.GetValue(cutoffsMaxKOption);
            var onlyStrictlyImproving = parse.GetValue(onlyStrictlyImprovingOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }
            if (maxK < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-k must be ≥ 1.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            if (fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No good fractions under --max-size {maxSize} --max-prime {maxPrime}.[/]");
                return 1;
            }

            var rows = KeysNeeded.ComputeCutoffs(fractions, maxK);
            KtetCutoffsTableRenderer.Render(rows, maxSize, maxPrime, maxK, onlyStrictlyImproving);
            return 0;
        });

        var ktetOption = new Option<int>("--ktet")
        {
            Description = "Number of equally-tempered keys per octave. The sweep emits one row per key (n = 0..k-1). Default 12.",
            DefaultValueFactory = _ => 12,
        };
        var keySweepBinRadiusOption = new Option<double?>("--bin-radius")
        {
            Description = "Optional override. Default: c_k, the exact worst-case k-tet covering radius for the chosen --ktet (every good fraction has a binnable key at this radius).",
        };
        var keySweepRatiosOption = new Option<double[]>("--ratios")
        {
            Description = "Input ratios on [1, 2), space-separated. Combined with --keys if both are given. At least one of --keys / --ratios is required.",
            AllowMultipleArgumentsPerToken = true,
        };
        var keySweepKeysOption = new Option<int[]>("--keys")
        {
            Description = "Key indices on a --ktet keyboard (0 to k-1), space-separated. Each key i is converted to ratio 2^(i/k). Combined with --ratios if both are given. At least one of --keys / --ratios is required.",
            AllowMultipleArgumentsPerToken = true,
        };

        var keySweepCommand = new Command(
            "key-sweep",
            "Sweep through the k keys of a --ktet equal-tempered system, treating each key as the reference, and bin renormalized input ratios against good fractions. Default --bin-radius is the c_k cutoff so every good fraction has a binnable key by construction.");
        keySweepCommand.Add(maxSizeOption);
        keySweepCommand.Add(maxPrimeOption);
        keySweepCommand.Add(keySweepRatiosOption);
        keySweepCommand.Add(keySweepKeysOption);
        keySweepCommand.Add(ktetOption);
        keySweepCommand.Add(keySweepBinRadiusOption);
        keySweepCommand.Add(onlyFullMatchesOption);
        keySweepCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var ratios = parse.GetValue(keySweepRatiosOption) ?? Array.Empty<double>();
            var keys = parse.GetValue(keySweepKeysOption) ?? Array.Empty<int>();
            var k = parse.GetValue(ktetOption);
            var binRadiusOverride = parse.GetValue(keySweepBinRadiusOption);
            var onlyFullMatches = parse.GetValue(onlyFullMatchesOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }
            if (k < 1)
            {
                AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]");
                return 1;
            }
            if (ratios.Length == 0 && keys.Length == 0)
            {
                AnsiConsole.MarkupLine("[red]must provide at least one of --keys or --ratios.[/]");
                return 1;
            }
            foreach (var r in ratios)
            {
                if (!(r >= 1.0 && r < 2.0))
                {
                    AnsiConsole.MarkupLine($"[red]--ratios value {r} is outside [[1, 2).[/]");
                    return 1;
                }
            }
            foreach (var key in keys)
            {
                if (key < 0 || key >= k)
                {
                    AnsiConsole.MarkupLine($"[red]--keys value {key} is outside [[0, {k - 1}]].[/]");
                    return 1;
                }
            }
            if (binRadiusOverride is double overrideValue && !(overrideValue > 0.0 && overrideValue < 1.0))
            {
                AnsiConsole.MarkupLine("[red]--bin-radius must be in (0, 1).[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            if (fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No good fractions under --max-size {maxSize} --max-prime {maxPrime}.[/]");
                return 1;
            }

            var combinedRatios = ratios
                .Concat(keys.Select(i => Math.Pow(2.0, (double)i / k)))
                .ToArray();
            var effectiveRadius = binRadiusOverride ?? KeysNeeded.WorstCaseForK(fractions, k).Radius;
            var rows = KeySweep.Compute(combinedRatios, fractions, k, effectiveRadius);
            KeySweepTableRenderer.Render(rows, fractions, keys, ratios, k, effectiveRadius, onlyFullMatches);
            return 0;
        });

        var placementLcmOption = new Option<int[]>("--lcm")
        {
            Description = "LCM(s) (wave pattern length) of the families to place — one row per value, in the order given.",
            Required = true,
            AllowMultipleArgumentsPerToken = true,
        };
        var placementAtOption = new Option<int>("--at")
        {
            Description = "Key index on a --ktet keyboard at which to anchor the family (must be in [0, ktet-1]).",
            Required = true,
        };

        var placementCommand = new Command(
            "placement",
            "Map the fractions of one LCM family to k-tet keys with the family anchored on a chosen key.");
        placementCommand.Add(maxSizeOption);
        placementCommand.Add(maxPrimeOption);
        placementCommand.Add(maxLcmOption);
        placementCommand.Add(placementLcmOption);
        placementCommand.Add(placementAtOption);
        placementCommand.Add(ktetOption);
        placementCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var lcms = parse.GetValue(placementLcmOption) ?? Array.Empty<int>();
            var at = parse.GetValue(placementAtOption);
            var k = parse.GetValue(ktetOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }
            if (lcms.Length == 0) { AnsiConsole.MarkupLine("[red]--lcm must contain at least one value.[/]"); return 1; }
            var badLcms = lcms.Where(v => v < 1).ToList();
            if (badLcms.Count > 0) { AnsiConsole.MarkupLine($"[red]--lcm values must be ≥ 1; got {string.Join(", ", badLcms)}.[/]"); return 1; }
            if (at < 0 || at >= k) { AnsiConsole.MarkupLine($"[red]--at value {at} is outside [[0, {k - 1}]].[/]"); return 1; }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);

            var rows = new List<(LcmFamily family, Placement placement)>(lcms.Length);
            var missing = new List<int>();
            foreach (var lcm in lcms)
            {
                var family = families.FirstOrDefault(f => f.Lcm == lcm);
                if (family.Fractions is null || family.Fractions.Count == 0)
                {
                    missing.Add(lcm);
                    continue;
                }
                rows.Add((family, Placements.Compute(family, at, k)));
            }

            if (missing.Count > 0)
            {
                AnsiConsole.MarkupLine($"[red]No LCM family exists at L={string.Join(", ", missing)} under --max-size {maxSize} / --max-prime {maxPrime} / --max-lcm {maxLcm}.[/]");
                return 1;
            }

            PlacementTableRenderer.Render(rows, k);
            return 0;
        });

        var renormLcmOption = new Option<int>("--lcm")
        {
            Description = "LCM (wave pattern length) of the family to renormalize onto each of its members.",
            Required = true,
        };

        var renormApproximateOption = new Option<bool>("--approximate")
        {
            Description = "Snap non-good renormalized fractions to the nearest good fraction and report the exact bin radius (and %) each renormalization needs to become all-good.",
        };

        var renormPerSnapCOption = new Option<bool>("--per-snap-c")
        {
            Description = "With --approximate, annotate each snapped good-column value with the exact bin radius (and %) that snap required.",
        };

        var renormLcmTradeoffOption = new Option<bool>("--lcm-tradeoff")
        {
            Description = "With --approximate, add a per-row LCM↔radius frontier: for each achievable wave-pattern length ≤ --max-lcm, the smallest bin radius (within --max-c) needed to snap the renormalization down to it. Accepting a worse per-fraction snap can hold the overall LCM lower.",
        };

        var renormMaxCOption = new Option<double>("--max-c")
        {
            Description = "With --lcm-tradeoff, the maximum bin radius c (0..1) a candidate snap may cost; caps no assignment can satisfy within it are omitted. Default 0.05 (5 %), intentionally above the ~0.5–1 % JND to leave the frontier room.",
            DefaultValueFactory = _ => 0.05,
        };

        var renormPlacementsOption = new Option<bool>("--placements")
        {
            Description = "With --approximate, add a Placement column expressing each rotation as a k-tet placement: '= L'@k' (exact isomorphism) or '⊆ L'@k' (renormalized subset) for rotations that reach a good LCM (≤ --max-lcm) within the syntonic comma (c ≤ 1/161); other rows show —.",
        };

        var renormKtetOption = new Option<int>("--ktet")
        {
            Description = "With --placements, the equal-tempered keyboard size used to place each rotation's base fraction. Default 12.",
            DefaultValueFactory = _ => 12,
        };

        var renormalizationsCommand = new Command(
            "renormalizations",
            "Renormalize one LCM family onto each of its member fractions, showing the resulting (isomorphic) fraction sets.");
        renormalizationsCommand.Add(maxSizeOption);
        renormalizationsCommand.Add(maxPrimeOption);
        renormalizationsCommand.Add(maxLcmOption);
        renormalizationsCommand.Add(renormLcmOption);
        renormalizationsCommand.Add(renormApproximateOption);
        renormalizationsCommand.Add(renormPerSnapCOption);
        renormalizationsCommand.Add(renormLcmTradeoffOption);
        renormalizationsCommand.Add(renormMaxCOption);
        renormalizationsCommand.Add(renormPlacementsOption);
        renormalizationsCommand.Add(renormKtetOption);
        renormalizationsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var lcm = parse.GetValue(renormLcmOption);
            var approximate = parse.GetValue(renormApproximateOption);
            var perSnapC = parse.GetValue(renormPerSnapCOption);
            var lcmTradeoff = parse.GetValue(renormLcmTradeoffOption);
            var maxC = parse.GetValue(renormMaxCOption);
            var placementsFlag = parse.GetValue(renormPlacementsOption);
            var ktet = parse.GetValue(renormKtetOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (lcm < 1) { AnsiConsole.MarkupLine("[red]--lcm must be ≥ 1.[/]"); return 1; }
            if (perSnapC && !approximate) { AnsiConsole.MarkupLine("[red]--per-snap-c requires --approximate.[/]"); return 1; }
            if (lcmTradeoff && !approximate) { AnsiConsole.MarkupLine("[red]--lcm-tradeoff requires --approximate.[/]"); return 1; }
            if (lcmTradeoff && maxC <= 0) { AnsiConsole.MarkupLine("[red]--max-c must be > 0.[/]"); return 1; }
            if (placementsFlag && !approximate) { AnsiConsole.MarkupLine("[red]--placements requires --approximate.[/]"); return 1; }
            if (placementsFlag && ktet < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var family = families.FirstOrDefault(f => f.Lcm == lcm);
            if (family.Fractions is null || family.Fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No LCM family exists at L={lcm} under --max-size {maxSize} / --max-prime {maxPrime} / --max-lcm {maxLcm}.[/]");
                return 1;
            }

            if (approximate)
            {
                var approxRows = family.Fractions
                    .Select(b => (b, RenormalizationApproximation.Snap(
                        Renormalization.Renormalize(family.Fractions, b), fractions)))
                    .ToList();
                IReadOnlyList<IReadOnlyList<SnapFrontierPoint>>? frontiers = lcmTradeoff
                    ? family.Fractions
                        .Select(b => RenormalizationApproximation.SnapFrontier(
                            Renormalization.Renormalize(family.Fractions, b), fractions, maxLcm, maxC))
                        .ToList()
                    : null;
                IReadOnlyList<PlacementImage>? placementImages = placementsFlag
                    ? approxRows
                        .Select(r => RenormalizationApproximation.AsPlacement(r.Item2, r.b, ktet, maxLcm, families))
                        .ToList()
                    : null;
                RenormalizationTableRenderer.RenderApproximate(family, approxRows, perSnapC: perSnapC, frontiers: frontiers, placements: placementImages);
                return 0;
            }

            var rows = family.Fractions
                .Select(b => (b, Renormalization.Renormalize(family.Fractions, b)))
                .ToList();
            RenormalizationTableRenderer.Render(family, rows);
            return 0;
        });

        var lcmSweepOption = new Option<int>("--lcm-sweep")
        {
            Description = "LCM of family A — swept across all k placements (at = 0..ktet-1).",
            Required = true,
        };
        var lcmRefOption = new Option<int>("--lcm-ref")
        {
            Description = "LCM of family B — held at @0 as the reference for overlap.",
            Required = true,
        };

        var familyOverlapCommand = new Command(
            "family-overlap",
            "Sweep all k placements of family A and report the key intersection with family B held at @0.");
        familyOverlapCommand.Add(maxSizeOption);
        familyOverlapCommand.Add(maxPrimeOption);
        familyOverlapCommand.Add(maxLcmOption);
        familyOverlapCommand.Add(lcmSweepOption);
        familyOverlapCommand.Add(lcmRefOption);
        familyOverlapCommand.Add(ktetOption);
        familyOverlapCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var lcmSweep = parse.GetValue(lcmSweepOption);
            var lcmRef = parse.GetValue(lcmRefOption);
            var k = parse.GetValue(ktetOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }
            if (lcmSweep < 1) { AnsiConsole.MarkupLine("[red]--lcm-sweep must be ≥ 1.[/]"); return 1; }
            if (lcmRef < 1) { AnsiConsole.MarkupLine("[red]--lcm-ref must be ≥ 1.[/]"); return 1; }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var familyA = families.FirstOrDefault(f => f.Lcm == lcmSweep);
            if (familyA.Fractions is null || familyA.Fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No LCM family exists at L={lcmSweep} under --max-size {maxSize} / --max-prime {maxPrime} / --max-lcm {maxLcm}.[/]");
                return 1;
            }
            var familyB = families.FirstOrDefault(f => f.Lcm == lcmRef);
            if (familyB.Fractions is null || familyB.Fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No LCM family exists at L={lcmRef} under --max-size {maxSize} / --max-prime {maxPrime} / --max-lcm {maxLcm}.[/]");
                return 1;
            }

            var (bKeysAtZero, rows) = Placements.OverlapSweep(familyA, familyB, k);
            FamilyOverlapTableRenderer.Render(lcmSweep, lcmRef, k, bKeysAtZero, rows);
            return 0;
        });

        var supersetsKeysOption = new Option<int[]>("--keys")
        {
            Description = "Target key indices on a --ktet keyboard, space-separated. Any integer is accepted and octave-normalized into [0, ktet-1] (e.g. 14 → 2, -1 → ktet-1). Duplicates are folded.",
            Required = true,
            AllowMultipleArgumentsPerToken = true,
        };

        var supersetsCompareOption = new Option<int[]>("--compare")
        {
            Description = "Optional second key set to compare against --keys. When given, supersets are split into three tables: common to both, unique to --keys, and unique to --compare. Octave-normalized and folded like --keys.",
            AllowMultipleArgumentsPerToken = true,
        };

        var supersetsCollapseOption = new Option<bool>("--collapse")
        {
            Description = "Collapse placements that cover the identical key set (isomorphic families sweep out the same keys) down to the lowest-LCM representative.",
        };

        var supersetsCommand = new Command(
            "supersets",
            "Enumerate every (lcm, at) placement whose k-tet keys are a superset of the given --keys; ranked by smallest extra-keys count. Pass --compare to split supersets against a second key set.");
        supersetsCommand.Add(maxSizeOption);
        supersetsCommand.Add(maxPrimeOption);
        supersetsCommand.Add(maxLcmOption);
        supersetsCommand.Add(supersetsKeysOption);
        supersetsCommand.Add(supersetsCompareOption);
        supersetsCommand.Add(supersetsCollapseOption);
        supersetsCommand.Add(ktetOption);
        supersetsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var keys = parse.GetValue(supersetsKeysOption) ?? Array.Empty<int>();
            var compare = parse.GetValue(supersetsCompareOption) ?? Array.Empty<int>();
            var collapse = parse.GetValue(supersetsCollapseOption);
            var k = parse.GetValue(ktetOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }
            if (keys.Length == 0) { AnsiConsole.MarkupLine("[red]--keys must contain at least one value.[/]"); return 1; }

            // Octave-normalize keys into [0, k) so callers can pass any integer (e.g. 14 → 2, -1 → k-1).
            var dedupKeys = keys.Select(key => ((key % k) + k) % k).Distinct().OrderBy(x => x).ToList();
            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var rows = Placements.FindSupersets(dedupKeys, families, k);
            if (collapse) rows = Placements.CollapseIsomorphic(rows);

            if (compare.Length == 0)
            {
                SupersetsTableRenderer.Render(dedupKeys, k, rows);
                return 0;
            }

            var compareKeys = compare.Select(key => ((key % k) + k) % k).Distinct().OrderBy(x => x).ToList();
            var compareRows = Placements.FindSupersets(compareKeys, families, k);
            if (collapse) compareRows = Placements.CollapseIsomorphic(compareRows);
            var (common, onlyA, onlyB) = Placements.CompareSupersets(rows, compareRows);
            SupersetsTableRenderer.RenderComparison(dedupKeys, compareKeys, k, common, onlyA, onlyB);
            return 0;
        });

        var superpositionsKeysOption = new Option<int[]>("--keys")
        {
            Description = "Target key indices on a --ktet keyboard, space-separated. Any integer is accepted and octave-normalized into [0, ktet-1] (e.g. 14 → 2, -1 → ktet-1). Duplicates are folded.",
            Required = true,
            AllowMultipleArgumentsPerToken = true,
        };
        var superpositionsMinBlockLcmOption = new Option<int>("--min-block-lcm")
        {
            Description = "Smallest LCM allowed for a building-block family (default 2, excluding the unison). Raise it to compose the target from larger patterns only, e.g. --min-block-lcm 8 to use the 8/9/10/12 families.",
            DefaultValueFactory = _ => 2,
        };
        var superpositionsMaxBlockLcmOption = new Option<int?>("--max-block-lcm")
        {
            Description = "Largest LCM allowed for a building-block family (defaults to --max-lcm). Lower it to compose the target from smaller patterns only, e.g. --max-block-lcm 12.",
            DefaultValueFactory = _ => null,
        };
        var superpositionsMaxResultsOption = new Option<int>("--max-results")
        {
            Description = "Cap on the number of decompositions listed.",
            DefaultValueFactory = _ => 200,
        };
        var superpositionsAnyReferenceOption = new Option<bool>("--any-reference")
        {
            Description = "Allow pieces to sit at different reference keys (anchors). Off by default, which keeps only decompositions whose pieces share one reference key.",
        };
        var superpositionsCollapseAliasesOption = new Option<bool>("--collapse-aliases")
        {
            Description = "Collapse decompositions that yield the identical union at the same reference to a single lowest-LCM representative, folding away isomorphic/renormalisation aliases (e.g. 5@0+8@0 = 8@0+10@0 = 8@0+20@0). Off by default.",
        };
        var superpositionsReferenceOption = new Option<int[]>("--reference")
        {
            Description = "Restrict to unique-reference decompositions anchored on the given key(s), space-separated. Any integer is accepted and octave-normalized into [0, ktet-1]. Incompatible with --any-reference. Empty (default) keeps all references.",
            AllowMultipleArgumentsPerToken = true,
        };

        var superpositionsCommand = new Command(
            "superpositions",
            "Enumerate minimal/irredundant ways to cover --keys as a union (superposition) of LCM-family placements. Building blocks may extend past the target; each reported decomposition lists its extra keys. Every piece uniquely covers at least one target key.");
        superpositionsCommand.Add(maxSizeOption);
        superpositionsCommand.Add(maxPrimeOption);
        superpositionsCommand.Add(maxLcmOption);
        superpositionsCommand.Add(superpositionsKeysOption);
        superpositionsCommand.Add(superpositionsMinBlockLcmOption);
        superpositionsCommand.Add(superpositionsMaxBlockLcmOption);
        superpositionsCommand.Add(superpositionsMaxResultsOption);
        superpositionsCommand.Add(superpositionsAnyReferenceOption);
        superpositionsCommand.Add(superpositionsCollapseAliasesOption);
        superpositionsCommand.Add(superpositionsReferenceOption);
        superpositionsCommand.Add(ktetOption);
        superpositionsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var keys = parse.GetValue(superpositionsKeysOption) ?? Array.Empty<int>();
            var minBlockLcm = parse.GetValue(superpositionsMinBlockLcmOption);
            var maxBlockLcm = parse.GetValue(superpositionsMaxBlockLcmOption) ?? maxLcm;
            var maxResults = parse.GetValue(superpositionsMaxResultsOption);
            var anyReference = parse.GetValue(superpositionsAnyReferenceOption);
            var collapseAliases = parse.GetValue(superpositionsCollapseAliasesOption);
            var referenceKeys = parse.GetValue(superpositionsReferenceOption) ?? Array.Empty<int>();
            var k = parse.GetValue(ktetOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }
            if (keys.Length == 0) { AnsiConsole.MarkupLine("[red]--keys must contain at least one value.[/]"); return 1; }
            if (minBlockLcm < 2) { AnsiConsole.MarkupLine("[red]--min-block-lcm must be ≥ 2.[/]"); return 1; }
            if (maxBlockLcm < minBlockLcm) { AnsiConsole.MarkupLine("[red]--max-block-lcm must be ≥ --min-block-lcm.[/]"); return 1; }
            if (maxResults < 1) { AnsiConsole.MarkupLine("[red]--max-results must be ≥ 1.[/]"); return 1; }
            if (anyReference && referenceKeys.Length > 0) { AnsiConsole.MarkupLine("[red]--reference cannot be combined with --any-reference (any-reference rows share no single anchor).[/]"); return 1; }

            // Octave-normalize keys into [0, k) so callers can pass any integer (e.g. 14 → 2, -1 → k-1).
            var dedupKeys = keys.Select(key => ((key % k) + k) % k).Distinct().OrderBy(x => x).ToList();
            var dedupReferences = referenceKeys.Select(key => ((key % k) + k) % k).Distinct().ToList();
            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var (rows, truncated) = Superpositions.Enumerate(dedupKeys, families, k, minBlockLcm, maxBlockLcm, maxResults, uniqueReference: !anyReference);
            rows = Superpositions.ApplyFilters(rows, dedupReferences, collapseAliases);
            SuperpositionsTableRenderer.Render(dedupKeys, k, minBlockLcm, maxBlockLcm, rows, truncated, uniqueReference: !anyReference);
            return 0;
        });

        var chordMelodyChordKeysOption = new Option<int[]>("--chord-keys")
        {
            Description = "Chord key indices on a 12-tet keyboard (each in [0, 11]), space-separated. Duplicates are folded.",
            Required = true,
            AllowMultipleArgumentsPerToken = true,
        };

        var chordMelodyMinSubsetNotesOption = new Option<int>("--min-subset-notes")
        {
            Description = "Minimum number of keys the shared subset S bridging a composite scale's placement pair must have (as in `table composite-scales`). Default 4; lower to admit smaller bridges and more composite rows. Single-placement rows are unaffected.",
            DefaultValueFactory = _ => 4,
        };

        var chordMelodyNameCompositesOption = new Option<bool>("--name-composites")
        {
            Description = "Relabel a row with its traditional scale name ({Short}@{Anchor} via the named-scale catalog) when its key set lands on one (single placements can name too, e.g. 24@0 → M@0); otherwise the row keeps its placement constituents. Default off (constituents only).",
            DefaultValueFactory = _ => false,
        };

        var chordMelodyCollapseIsomorphicOption = new Option<bool>("--collapse-isomorphic")
        {
            Description = "Declutter: relabel each composite constituent to the representative of its key set (power-of-2 LCM preferred, then lowest LCM, then anchor) and dedupe. Default off (raw labels).",
            DefaultValueFactory = _ => false,
        };

        var chordMelodyPoolMaximalOption = new Option<bool>("--pool-maximal")
        {
            Description = "Declutter: keep only the maximal containing placements P_A/P_B and the maximal shared subsets S in composite constituent labels. Default off (raw).",
            DefaultValueFactory = _ => false,
        };

        var chordMelodyFlagCollapseOption = new Option<bool>("--flag-collapse")
        {
            Description = "Flag (yellow) the melody-note cell that collapses a single lcm-15 / lcm-20 placement under the preference principle — the key (At+8) mod 12 for lcm-15, (At+3) mod 12 for lcm-20 — reinterpreting it as a prime-5-free lcm-24 pattern. Rows and other cells are unchanged. Default off.",
            DefaultValueFactory = _ => false,
        };

        var chordMelodyCommand = new Command(
            "chord-melody",
            "Matrix view for playing melody with chords: rows are the placements and composite scales (each a bridged placement pair sharing a subset of ≥ --min-subset-notes keys, as in `table composite-scales`) whose key set contains the chord; columns are the 12 keys. Reading column K shows which scale rows survive playing key K as melody — i.e. which scale that note implies. Rows show placement constituents by default; --name-composites relabels a row with its traditional scale name when its key set matches one. 12-tet only.");
        chordMelodyCommand.Add(maxSizeOption);
        chordMelodyCommand.Add(maxPrimeOption);
        chordMelodyCommand.Add(maxLcmOption);
        chordMelodyCommand.Add(chordMelodyChordKeysOption);
        chordMelodyCommand.Add(ktetOption);
        chordMelodyCommand.Add(chordMelodyMinSubsetNotesOption);
        chordMelodyCommand.Add(chordMelodyNameCompositesOption);
        chordMelodyCommand.Add(chordMelodyCollapseIsomorphicOption);
        chordMelodyCommand.Add(chordMelodyPoolMaximalOption);
        chordMelodyCommand.Add(chordMelodyFlagCollapseOption);
        chordMelodyCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var chordKeys = parse.GetValue(chordMelodyChordKeysOption) ?? Array.Empty<int>();
            var k = parse.GetValue(ktetOption);
            var minSubsetNotes = parse.GetValue(chordMelodyMinSubsetNotesOption);
            var nameComposites = parse.GetValue(chordMelodyNameCompositesOption);
            var collapseIsomorphic = parse.GetValue(chordMelodyCollapseIsomorphicOption);
            var poolMaximal = parse.GetValue(chordMelodyPoolMaximalOption);
            var flagCollapse = parse.GetValue(chordMelodyFlagCollapseOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (minSubsetNotes < 1) { AnsiConsole.MarkupLine("[red]--min-subset-notes must be ≥ 1.[/]"); return 1; }
            if (k != 12) { AnsiConsole.MarkupLine("[red]--ktet must be 12 (composite scales are a 12-tet concept).[/]"); return 1; }
            if (chordKeys.Length == 0) { AnsiConsole.MarkupLine("[red]--chord-keys must contain at least one value.[/]"); return 1; }
            foreach (var key in chordKeys)
            {
                if (key < 0 || key >= k)
                {
                    AnsiConsole.MarkupLine($"[red]--chord-keys value {key} is outside [[0, {k - 1}]].[/]");
                    return 1;
                }
            }

            var dedupChord = chordKeys.Distinct().OrderBy(x => x).ToList();
            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var rows = ChordMelody.ContainingChord(
                dedupChord, families, minSubsetNotes, collapseIsomorphic, poolMaximal, k);
            ChordMelodyTableRenderer.Render(dedupChord, k, rows, nameComposites, flagCollapse);
            return 0;
        });

        var progressionOriginKeysOption = new Option<int[]>("--origin-keys")
        {
            Description = "Origin-chord key indices on a 12-tet keyboard (each in [0, 11]), space-separated. Any set of keys. Duplicates are folded.",
            Required = true,
            AllowMultipleArgumentsPerToken = true,
        };

        var progressionTargetKeysOption = new Option<int[]>("--target-keys")
        {
            Description = "Target-chord key indices (each in [0, 11]), space-separated. Mutually exclusive with --target-shape; exactly one is required. Prints the origin→target progression as unified origin/bridge/target rows (placement reach) or its composite-scale hosts (composite reach).",
            AllowMultipleArgumentsPerToken = true,
        };

        var progressionTargetShapeOption = new Option<int[]>("--target-shape")
        {
            Description = "Target-chord keys parsed as a *shape* (transposition class / necklace), space-separated. Mutually exclusive with --target-keys; exactly one is required. Canonicalises the keys to their necklace (so 0 4 7 and 5 9 0 both give the major shape) and sweeps all 12 root positions against the fixed origin, rendering one column per root.",
            AllowMultipleArgumentsPerToken = true,
        };

        var progressionComplementOption = new Option<bool>("--complement")
        {
            Description = "Sweep every target shape over a --min-notes..--max-notes range across all 12 roots against the fixed origin and list the concrete target key sets with NO progression (Unreachable — neither placement nor composite), grouped by shape. Mutually exclusive with --target-keys / --target-shape.",
            DefaultValueFactory = _ => false,
        };

        var progressionShapesOnlyOption = new Option<bool>("--shapes-only")
        {
            Description = "With --complement, collapse each row to just the unreachable shape and a count of its unreachable concrete targets (a high-level overview), omitting the per-root key sets. Ignored without --complement.",
            DefaultValueFactory = _ => false,
        };

        var progressionMinNotesOption = new Option<int>("--min-notes")
        {
            Description = "Minimum number of notes per target shape (--complement only). Default 2.",
            DefaultValueFactory = _ => 2,
        };

        var progressionMaxNotesOption = new Option<int>("--max-notes")
        {
            Description = "Maximum number of notes per target shape (--complement only). Default 7.",
            DefaultValueFactory = _ => 7,
        };

        var progressionMinSubsetNotesOption = new Option<int>("--min-subset-notes")
        {
            Description = "Minimum number of keys a good-LCM family placement must have to serve as the shared bridge S of a bridged placement progression (and of a composite scale's constituents). Default 2 (dyads allowed); raise to restrict to larger bridging families.",
            DefaultValueFactory = _ => 2,
        };

        var progressionCollapseIsomorphicOption = new Option<bool>("--collapse-isomorphic")
        {
            Description = "Declutter: relabel each placement to the representative of its key set, preferring a power-of-2 LCM (4 over 3, 8 over 9/10/12), then lowest LCM, then anchor, and dedupe. Reachability is unaffected. Default off (raw labels).",
            DefaultValueFactory = _ => false,
        };

        var progressionPoolMaximalOption = new Option<bool>("--pool-maximal")
        {
            Description = "Declutter: keep only the maximal containing placements P_A/P_B (by key-set inclusion) and the maximal shared subsets S. Lossless for existence, so reachability is unaffected. Default off (raw).",
            DefaultValueFactory = _ => false,
        };

        var progressionDropCollapsedOption = new Option<string>("--drop-collapsed")
        {
            Description = "Disqualify unstable placements collapsed by their respective chord (collapsing key is a chord key) — lcm-15 (key (At+8) mod 12) and lcm-20 (key (At+3) mod 12) — so they no longer count toward reachability or appear as bridges: 'none' (default), 'origin' (origin-chord side), 'target' (target side), or 'both'. 12-tet only.",
            DefaultValueFactory = _ => "none",
        };

        var progressionNameCompositesOption = new Option<bool>("--name-composites")
        {
            Description = "Label form only (bridged & composite-tier progressions): name the composite scale each spans — the stable union P_A ∪ P_B relabelled {Short}@{Anchor} via the named-scale catalog when it lands on one (folding the S-variant triplets, since the union ignores which S was chosen), else keep the raw P_A·S·P_B constituents. Single-placement progressions always keep {Lcm}@{At}. Does not change which progressions appear or the reach. Ignored with --complement. Default off.",
            DefaultValueFactory = _ => false,
        };

        var progressionCommand = new Command(
            "progression",
            "Placement progressions and composite placement progressions between two 12-tet chords. A placement progression connects the chords through a triplet of LCM-family placements (origin placement → bridge → target placement), in two shapes: one placement holds both chords (origin = bridge = target), or two placements P_A ⊇ origin, P_B ⊇ target are bridged by a shared subset family S of ≥ --min-subset-notes keys (P_A·S·P_B). When no placement progression exists, a composite placement progression may still host the move — a composite scale (the key-union of two bridged placements) containing it. Prints the required origin→target pair's placement-progression triplets as unified origin/bridge/target rows (placement reach), or its composite-scale hosts (composite reach), or reports it unreachable. Bridge lists are raw by default; --collapse-isomorphic and --pool-maximal declutter them without changing reachability. 12-tet only.");
        progressionCommand.Add(maxSizeOption);
        progressionCommand.Add(maxPrimeOption);
        progressionCommand.Add(maxLcmOption);
        progressionCommand.Add(progressionOriginKeysOption);
        progressionCommand.Add(progressionTargetKeysOption);
        progressionCommand.Add(progressionTargetShapeOption);
        progressionCommand.Add(progressionComplementOption);
        progressionCommand.Add(progressionShapesOnlyOption);
        progressionCommand.Add(progressionMinNotesOption);
        progressionCommand.Add(progressionMaxNotesOption);
        progressionCommand.Add(progressionMinSubsetNotesOption);
        progressionCommand.Add(progressionCollapseIsomorphicOption);
        progressionCommand.Add(progressionPoolMaximalOption);
        progressionCommand.Add(progressionDropCollapsedOption);
        progressionCommand.Add(progressionNameCompositesOption);
        progressionCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var originKeys = parse.GetValue(progressionOriginKeysOption) ?? Array.Empty<int>();
            var targetKeys = parse.GetValue(progressionTargetKeysOption) ?? Array.Empty<int>();
            var shapeKeys = parse.GetValue(progressionTargetShapeOption) ?? Array.Empty<int>();
            var complement = parse.GetValue(progressionComplementOption);
            var shapesOnly = parse.GetValue(progressionShapesOnlyOption);
            var minNotes = parse.GetValue(progressionMinNotesOption);
            var maxNotes = parse.GetValue(progressionMaxNotesOption);
            var minSubsetNotes = parse.GetValue(progressionMinSubsetNotesOption);
            var collapseIsomorphic = parse.GetValue(progressionCollapseIsomorphicOption);
            var poolMaximal = parse.GetValue(progressionPoolMaximalOption);
            var dropCollapsedString = parse.GetValue(progressionDropCollapsedOption) ?? "none";
            var nameComposites = parse.GetValue(progressionNameCompositesOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (minSubsetNotes < 1) { AnsiConsole.MarkupLine("[red]--min-subset-notes must be ≥ 1.[/]"); return 1; }
            if (originKeys.Length == 0) { AnsiConsole.MarkupLine("[red]--origin-keys must contain at least one value.[/]"); return 1; }
            var useShape = shapeKeys.Length > 0;
            var modeCount = (targetKeys.Length > 0 ? 1 : 0) + (useShape ? 1 : 0) + (complement ? 1 : 0);
            if (modeCount > 1)
            {
                AnsiConsole.MarkupLine("[red]--target-keys, --target-shape and --complement are mutually exclusive — give exactly one.[/]");
                return 1;
            }
            if (modeCount == 0)
            {
                AnsiConsole.MarkupLine("[red]exactly one of --target-keys, --target-shape or --complement is required.[/]");
                return 1;
            }
            if (complement)
            {
                if (minNotes < 1) { AnsiConsole.MarkupLine("[red]--min-notes must be ≥ 1.[/]"); return 1; }
                if (maxNotes < minNotes) { AnsiConsole.MarkupLine("[red]--max-notes must be ≥ --min-notes.[/]"); return 1; }
            }
            foreach (var key in originKeys)
            {
                if (key < 0 || key >= 12)
                {
                    AnsiConsole.MarkupLine($"[red]--origin-keys value {key} is outside [[0, 11]].[/]");
                    return 1;
                }
            }
            var targetOption = useShape ? "--target-shape" : "--target-keys";
            foreach (var key in useShape ? shapeKeys : targetKeys)
            {
                if (key < 0 || key >= 12)
                {
                    AnsiConsole.MarkupLine($"[red]{targetOption} value {key} is outside [[0, 11]].[/]");
                    return 1;
                }
            }

            var dropCollapsed = dropCollapsedString.ToLowerInvariant() switch
            {
                "none" => CollapseFilter.None,
                "origin" => CollapseFilter.Origin,
                "target" => CollapseFilter.Target,
                "both" => CollapseFilter.Both,
                _ => (CollapseFilter?)null,
            };
            if (dropCollapsed is null)
            {
                AnsiConsole.MarkupLine($"[red]--drop-collapsed value '{dropCollapsedString}' is not one of none|origin|target|both.[/]");
                return 1;
            }

            var dedupOrigin = originKeys.Distinct().OrderBy(x => x).ToList();
            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);

            if (complement)
            {
                var complementRows = ChordProgressions.EnumerateUnreachableTargets(
                    dedupOrigin, families, minNotes, maxNotes, minSubsetNotes,
                    collapseIsomorphic, poolMaximal, dropCollapsed.Value, 12);
                ProgressionTableRenderer.RenderComplement(
                    dedupOrigin, minNotes, maxNotes, minSubsetNotes, collapseIsomorphic, poolMaximal,
                    dropCollapsed.Value, complementRows, shapesOnly);
                return 0;
            }

            if (useShape)
            {
                // Parse the keys as a transposition class and sweep all 12 root positions against the
                // fixed origin. Build the composite catalog once and share it across the 12 calls.
                var shape = Chords.Canonicalize(shapeKeys.Distinct().ToList(), 12).Keys;
                var catalog = CompositeProgressions.Catalog(
                    families, minSubsetNotes, collapseIsomorphic, poolMaximal, 12);
                var rows = new List<(int Root, ProgressionReach Reach, IReadOnlyList<ProgressionTriplet> Triplets)>(12);
                for (var root = 0; root < 12; root++)
                {
                    var target = shape.Select(k => (k + root) % 12).OrderBy(k => k).ToList();
                    var (rootReach, rootTriplets) = ChordProgressions.ComputePairReach(
                        dedupOrigin, target, families, minSubsetNotes,
                        collapseIsomorphic, poolMaximal, dropCollapsed.Value, 12, catalog);
                    rows.Add((root, rootReach, rootTriplets));
                }
                ProgressionTableRenderer.RenderShape(
                    dedupOrigin, shape, minSubsetNotes, collapseIsomorphic, poolMaximal,
                    dropCollapsed.Value, rows, nameComposites);
                return 0;
            }

            var dedupTarget = targetKeys.Distinct().OrderBy(x => x).ToList();
            var (reach, triplets) = ChordProgressions.ComputePairReach(
                dedupOrigin, dedupTarget, families, minSubsetNotes,
                collapseIsomorphic, poolMaximal, dropCollapsed.Value);
            ProgressionTableRenderer.RenderPair(
                dedupOrigin, dedupTarget, minSubsetNotes, collapseIsomorphic, poolMaximal,
                dropCollapsed.Value, reach, triplets, nameComposites);
            return 0;
        });

        var compositeScalesMinSubsetNotesOption = new Option<int>("--min-subset-notes")
        {
            Description = "Minimum number of keys the shared subset S (a good-LCM family placement bridging the pair) must have. Default 4, so S is a substantial 18/8 parent (harm's S=18 has 6 keys); lower to admit smaller bridges and more scales.",
            DefaultValueFactory = _ => 4,
        };

        var compositeScalesStableOption = new Option<bool>("--stable")
        {
            Description = "Opt-in: use the stable form of any collapsing (prime-5: lcm-15/20) constituent and drop its collapse key from the whole union. Default off — the base case emits every composite scale's raw union (nothing dropped). Pass --stable to recover the stabilized scales (harm@9 = 15@11·18@2·24@0 requires it; without --stable the raw union keeps the collapse key).",
            DefaultValueFactory = _ => false,
        };

        var compositeScalesCollapseIsomorphicOption = new Option<bool>("--collapse-isomorphic")
        {
            Description = "Declutter: relabel each constituent placement to the representative of its key set, preferring a power-of-2 LCM (4 over 3, 8 over 9/10/12), then lowest LCM, then anchor, and dedupe. Default off (raw labels).",
            DefaultValueFactory = _ => false,
        };

        var compositeScalesPoolMaximalOption = new Option<bool>("--pool-maximal")
        {
            Description = "Declutter: keep only the maximal containing placements P_A/P_B (by key-set inclusion) and the maximal shared subsets S. Default off (raw).",
            DefaultValueFactory = _ => false,
        };

        var compositeScalesDedupeTranspositionOption = new Option<bool>("--dedupe-transposition")
        {
            Description = "Fold the 12 transpositions of each scale to one representative (lowest constituent LCMs/anchors). Default on; turn off to list every anchored instance.",
            DefaultValueFactory = _ => true,
        };

        var compositeScalesCommand = new Command(
            "composite-scales",
            "Catalog non-LCM \"composite\" scales: each is the key-union of a distinct placement pair (P_A, P_B) sharing an LCM-family subset S of ≥ --min-subset-notes keys (a bridged placement walk read as a frozen scale). Emits the concrete 12-tet key set to play plus the P_A·S·P_B constituents it is composed of. --stable removes collapse keys of collapsing placements from the union; off by default so the base case emits every composite scale's raw union (pass --stable to recover the stabilized scales — harm@9 = 15@11·18@2·24@0 requires it). --dedupe-transposition (default) keeps one anchor per necklace; --collapse-isomorphic / --pool-maximal declutter labels. 12-tet only.");
        compositeScalesCommand.Add(maxSizeOption);
        compositeScalesCommand.Add(maxPrimeOption);
        compositeScalesCommand.Add(maxLcmOption);
        compositeScalesCommand.Add(compositeScalesMinSubsetNotesOption);
        compositeScalesCommand.Add(compositeScalesStableOption);
        compositeScalesCommand.Add(compositeScalesCollapseIsomorphicOption);
        compositeScalesCommand.Add(compositeScalesPoolMaximalOption);
        compositeScalesCommand.Add(compositeScalesDedupeTranspositionOption);
        compositeScalesCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var minSubsetNotes = parse.GetValue(compositeScalesMinSubsetNotesOption);
            var stable = parse.GetValue(compositeScalesStableOption);
            var collapseIsomorphic = parse.GetValue(compositeScalesCollapseIsomorphicOption);
            var poolMaximal = parse.GetValue(compositeScalesPoolMaximalOption);
            var dedupeTransposition = parse.GetValue(compositeScalesDedupeTranspositionOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (minSubsetNotes < 1) { AnsiConsole.MarkupLine("[red]--min-subset-notes must be ≥ 1.[/]"); return 1; }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var scales = CompositeScales.Enumerate(
                families, minSubsetNotes, stable, collapseIsomorphic, poolMaximal, dedupeTransposition);
            CompositeScaleTableRenderer.Render(
                scales, minSubsetNotes, stable, collapseIsomorphic, poolMaximal, dedupeTransposition);
            return 0;
        });

        var voicingsLcmOption = new Option<int?>("--lcm")
        {
            Description = "LCM (wave pattern length) of the family whose @0 placement we enumerate voicings of. Mutually exclusive with --keys.",
            DefaultValueFactory = _ => null,
        };

        var voicingsKeysOption = new Option<int[]>("--keys")
        {
            Description = "Key indices on a --ktet keyboard (each in [0, ktet-1]), space-separated. Duplicates are folded. Mutually exclusive with --lcm.",
            AllowMultipleArgumentsPerToken = true,
        };

        var voicingsCommand = new Command(
            "voicings",
            "Enumerate ascending voicings of an L@0 placement (via --lcm) or a direct key set (via --keys). Voicings avoid the semitone (interval 1) and visit each key exactly once. Per root, only the lowest-penalty voicings are emitted; penalty is 0 for triadic intervals {3,4}, 1 for {2,5}, and (i-4) for i≥6 wides.");
        voicingsCommand.Add(maxSizeOption);
        voicingsCommand.Add(maxPrimeOption);
        voicingsCommand.Add(maxLcmOption);
        voicingsCommand.Add(voicingsLcmOption);
        voicingsCommand.Add(voicingsKeysOption);
        voicingsCommand.Add(ktetOption);
        voicingsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var lcm = parse.GetValue(voicingsLcmOption);
            var keys = parse.GetValue(voicingsKeysOption) ?? Array.Empty<int>();
            var k = parse.GetValue(ktetOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }

            var hasLcm = lcm.HasValue;
            var hasKeys = keys.Length > 0;
            if (hasLcm == hasKeys)
            {
                AnsiConsole.MarkupLine("[red]must provide exactly one of --lcm or --keys.[/]");
                return 1;
            }

            if (hasKeys)
            {
                foreach (var key in keys)
                {
                    if (key < 0 || key >= k)
                    {
                        AnsiConsole.MarkupLine($"[red]--keys value {key} is outside [[0, {k - 1}]].[/]");
                        return 1;
                    }
                }

                var dedupKeys = keys.Distinct().OrderBy(x => x).ToList();
                var voicings = Voicings.EnumerateBestPerRoot(dedupKeys, k);
                VoicingsTableRenderer.Render(lcm: null, at: null, k, dedupKeys, voicings);
                return 0;
            }

            if (lcm < 1) { AnsiConsole.MarkupLine("[red]--lcm must be ≥ 1.[/]"); return 1; }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var family = families.FirstOrDefault(f => f.Lcm == lcm);
            if (family.Fractions is null || family.Fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No LCM family exists at L={lcm} under --max-size {maxSize} / --max-prime {maxPrime} / --max-lcm {maxLcm}.[/]");
                return 1;
            }

            var placement = Placements.Compute(family, at: 0, k);
            var familyVoicings = Voicings.EnumerateBestPerRoot(placement.Keys, k);
            VoicingsTableRenderer.Render(lcm, at: 0, k, placement.Keys, familyVoicings);
            return 0;
        });

        var subsetsLcmOption = new Option<int?>("--lcm")
        {
            Description = "LCM (wave pattern length) of the family whose placement's keys form the base set. Combined with --at. Mutually exclusive with --keys.",
            DefaultValueFactory = _ => null,
        };
        var subsetsAtOption = new Option<int>("--at")
        {
            Description = "Anchor key for the --lcm placement (the family's reference maps here). Default 0.",
            DefaultValueFactory = _ => 0,
        };
        var subsetsKeysOption = new Option<int[]>("--keys")
        {
            Description = "Base key indices on a --ktet keyboard, space-separated. Any integer is accepted and octave-normalized into [0, ktet-1]. Duplicates are folded. Mutually exclusive with --lcm.",
            AllowMultipleArgumentsPerToken = true,
        };
        var subsetsOnlyFullMatchesOption = new Option<bool>("--only-full-matches")
        {
            Description = "Restrict to strict full matches (every subset key bins uniquely). By default ambiguous full matches are included too.",
            DefaultValueFactory = _ => false,
        };
        var subsetsMaxResultsOption = new Option<int>("--max-results")
        {
            Description = "Maximum number of subset rows to display. Default 200.",
            DefaultValueFactory = _ => 200,
        };
        var subsetsAmbiguousMatchesOption = new Option<int>("--ambiguous-matches")
        {
            Description = "Maximum number of candidate LCMs to list per ambiguous cell, ascending best-fit first (e.g. \"8? 9?\"). Default 1.",
            DefaultValueFactory = _ => 1,
        };

        var subsetsCommand = new Command(
            "subsets",
            "Enumerate every size-≥2 subset of a key set (from --lcm@--at or --keys) and key-sweep each one, reporting the LCM families those subsets full-match and the reference keys where they do. Surfaces the renormalized-subset relations of the lcm-families graph at the keyboard level.");
        subsetsCommand.Add(maxSizeOption);
        subsetsCommand.Add(maxPrimeOption);
        subsetsCommand.Add(maxLcmOption);
        subsetsCommand.Add(subsetsLcmOption);
        subsetsCommand.Add(subsetsAtOption);
        subsetsCommand.Add(subsetsKeysOption);
        subsetsCommand.Add(ktetOption);
        subsetsCommand.Add(keySweepBinRadiusOption);
        subsetsCommand.Add(subsetsOnlyFullMatchesOption);
        subsetsCommand.Add(subsetsMaxResultsOption);
        subsetsCommand.Add(subsetsAmbiguousMatchesOption);
        subsetsCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var lcm = parse.GetValue(subsetsLcmOption);
            var at = parse.GetValue(subsetsAtOption);
            var keys = parse.GetValue(subsetsKeysOption) ?? Array.Empty<int>();
            var k = parse.GetValue(ktetOption);
            var binRadiusOverride = parse.GetValue(keySweepBinRadiusOption);
            var strictOnly = parse.GetValue(subsetsOnlyFullMatchesOption);
            var maxResults = parse.GetValue(subsetsMaxResultsOption);
            var ambiguousMatches = parse.GetValue(subsetsAmbiguousMatchesOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }
            if (maxResults < 1) { AnsiConsole.MarkupLine("[red]--max-results must be ≥ 1.[/]"); return 1; }
            if (ambiguousMatches < 1) { AnsiConsole.MarkupLine("[red]--ambiguous-matches must be ≥ 1.[/]"); return 1; }
            if (binRadiusOverride is double overrideValue && !(overrideValue > 0.0 && overrideValue < 1.0))
            {
                AnsiConsole.MarkupLine("[red]--bin-radius must be in (0, 1).[/]");
                return 1;
            }

            var hasLcm = lcm.HasValue;
            var hasKeys = keys.Length > 0;
            if (hasLcm == hasKeys)
            {
                AnsiConsole.MarkupLine("[red]must provide exactly one of --lcm or --keys.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            if (fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No good fractions under --max-size {maxSize} --max-prime {maxPrime}.[/]");
                return 1;
            }

            IReadOnlyList<int> baseKeys;
            string inputLabel;
            if (hasKeys)
            {
                baseKeys = keys.Select(key => ((key % k) + k) % k).Distinct().OrderBy(x => x).ToList();
                inputLabel = $"{{{string.Join(" ", baseKeys)}}}";
            }
            else
            {
                if (lcm < 1) { AnsiConsole.MarkupLine("[red]--lcm must be ≥ 1.[/]"); return 1; }

                var families = LcmFamilies.Compute(fractions, maxLcm);
                var family = families.FirstOrDefault(f => f.Lcm == lcm);
                if (family.Fractions is null || family.Fractions.Count == 0)
                {
                    AnsiConsole.MarkupLine($"[red]No LCM family exists at L={lcm} under --max-size {maxSize} / --max-prime {maxPrime} / --max-lcm {maxLcm}.[/]");
                    return 1;
                }

                var normalizedAt = ((at % k) + k) % k;
                var placement = Placements.Compute(family, normalizedAt, k);
                baseKeys = placement.Keys.Distinct().OrderBy(x => x).ToList();
                inputLabel = $"{lcm}@{normalizedAt}";
            }

            if (baseKeys.Count < 2)
            {
                AnsiConsole.MarkupLine("[red]need at least 2 distinct base keys to form subsets.[/]");
                return 1;
            }

            var effectiveRadius = binRadiusOverride ?? KeysNeeded.WorstCaseForK(fractions, k).Radius;
            var (matches, truncated) = Subsets.Enumerate(baseKeys, fractions, k, effectiveRadius, strictOnly, maxResults);
            SubsetsTableRenderer.Render(inputLabel, baseKeys, matches, k, effectiveRadius, strictOnly, truncated, ambiguousMatches);
            return 0;
        });

        var chordsMinNotesOption = new Option<int>("--min-notes")
        {
            Description = "Minimum number of notes per chord. Default 2.",
            DefaultValueFactory = _ => 2,
        };
        var chordsMaxNotesOption = new Option<int>("--max-notes")
        {
            Description = "Maximum number of notes per chord. Default 7.",
            DefaultValueFactory = _ => 7,
        };
        var chordsMaxResultsOption = new Option<int>("--max-results")
        {
            Description = "Maximum number of chord rows to display. Default 1000.",
            DefaultValueFactory = _ => 1000,
        };
        var chordsNoMinorSecondsOption = new Option<bool>("--no-minor-seconds")
        {
            Description = "Drop every chord containing a minor second (any two notes a semitone "
                + "apart), including the bare dyad and the whole major-seventh class. 12-tet only.",
        };
        var chordsAllowMaj7Option = new Option<bool>("--allow-maj7")
        {
            Description = "Keep chords with a single semitone, re-voiced as a major seventh (top note "
                + "a semitone below the octave, e.g. 0 4 7 11); still drops chords with two or more "
                + "semitones. Implies --no-minor-seconds. 12-tet only.",
        };
        var chordsNoTritonesOption = new Option<bool>("--no-tritones")
        {
            Description = "Drop every chord containing a tritone (any two notes six semitones apart), "
                + "including tritone-stacked chords like the diminished seventh 0 3 6 9. 12-tet only.",
        };
        var chordsAllowDimOption = new Option<bool>("--allow-dim")
        {
            Description = "Keep chords whose every tritone belongs to a diminished triad (p, p+3, p+6), "
                + "e.g. 0 3 6, 0 3 6 9, 0 3 6 8 (the dominant seventh); still drops chords with an "
                + "unjustified tritone. Implies --no-tritones. 12-tet only.",
        };
        var chordsLcmOnlyOption = new Option<bool>("--lcm-only")
        {
            Description = "Keep only chords that are a subset of ≥1 available LCM family — the LCM "
                + "approach; equivalent to hiding rows with an empty Placements column. Bounded by "
                + "--max-lcm.",
        };
        var chordsExplicitPlacementsOption = new Option<bool>("--explicit-placements")
        {
            Description = "Show every containing placement in the Placements column instead of "
                + "collapsing isomorphic duplicates (those covering the same keys) to the lowest LCM.",
        };

        var chordsCommand = new Command(
            "chords",
            "Enumerate the unique chords of a --ktet keyboard, deduplicated under transposition (each chord and all its transpositions count once, e.g. 0 4 7 = 0 3 8 = 0 5 9). Lists the canonical key set, its interval gaps around the octave, and its orbit size (number of distinct transpositions). Filtered by note count via --min-notes / --max-notes.");
        chordsCommand.Add(ktetOption);
        chordsCommand.Add(chordsMinNotesOption);
        chordsCommand.Add(chordsMaxNotesOption);
        chordsCommand.Add(chordsMaxResultsOption);
        chordsCommand.Add(chordsNoMinorSecondsOption);
        chordsCommand.Add(chordsAllowMaj7Option);
        chordsCommand.Add(chordsNoTritonesOption);
        chordsCommand.Add(chordsAllowDimOption);
        chordsCommand.Add(chordsLcmOnlyOption);
        chordsCommand.Add(chordsExplicitPlacementsOption);
        chordsCommand.Add(maxSizeOption);
        chordsCommand.Add(maxPrimeOption);
        chordsCommand.Add(maxLcmOption);
        chordsCommand.SetAction(parse =>
        {
            var k = parse.GetValue(ktetOption);
            var minNotes = parse.GetValue(chordsMinNotesOption);
            var maxNotes = parse.GetValue(chordsMaxNotesOption);
            var maxResults = parse.GetValue(chordsMaxResultsOption);
            var allowMaj7 = parse.GetValue(chordsAllowMaj7Option);
            var noMinorSeconds = parse.GetValue(chordsNoMinorSecondsOption) || allowMaj7;
            var allowDim = parse.GetValue(chordsAllowDimOption);
            var noTritones = parse.GetValue(chordsNoTritonesOption) || allowDim;
            var lcmOnly = parse.GetValue(chordsLcmOnlyOption);
            var explicitPlacements = parse.GetValue(chordsExplicitPlacementsOption);
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);

            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }
            if (k > 48) { AnsiConsole.MarkupLine("[red]--ktet must be ≤ 48 (enumeration grows combinatorially).[/]"); return 1; }
            if (minNotes < 1) { AnsiConsole.MarkupLine("[red]--min-notes must be ≥ 1.[/]"); return 1; }
            if (maxNotes < minNotes) { AnsiConsole.MarkupLine("[red]--max-notes must be ≥ --min-notes.[/]"); return 1; }
            if (minNotes > k) { AnsiConsole.MarkupLine($"[red]--min-notes {minNotes} exceeds --ktet {k}.[/]"); return 1; }
            if (maxResults < 1) { AnsiConsole.MarkupLine("[red]--max-results must be ≥ 1.[/]"); return 1; }
            if (noMinorSeconds && k != 12) { AnsiConsole.MarkupLine("[red]--no-minor-seconds / --allow-maj7 only apply to --ktet 12 (minor second / major seventh are a 12-tet concept).[/]"); return 1; }
            if (noTritones && k != 12) { AnsiConsole.MarkupLine("[red]--no-tritones / --allow-dim only apply to --ktet 12 (the tritone is a 12-tet interval).[/]"); return 1; }
            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }

            var effectiveMaxNotes = Math.Min(maxNotes, k);
            var (chords, truncated) = Chords.Enumerate(k, minNotes, effectiveMaxNotes, maxResults, noMinorSeconds, allowMaj7, noTritones, allowDim);
            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var placements = chords.Select(c => Placements.FindSupersets(c.Keys, families, k)).ToList();

            if (!explicitPlacements)
            {
                // Default: fold placements that cover the same keys (isomorphic / coincident) to
                // their lowest LCM. Independent of --lcm-only, which only checks Count > 0.
                placements = placements.Select(Placements.CollapseIsomorphic).ToList();
            }

            if (lcmOnly)
            {
                // The LCM approach: keep only necklaces that some family placement contains — the
                // same set the retired `lcm-chords` command enumerated bottom-up (proven equal).
                var kept = chords.Zip(placements, (chord, rows) => (chord, rows))
                    .Where(pair => pair.rows.Count > 0)
                    .ToList();
                chords = kept.Select(pair => pair.chord).ToList();
                placements = kept.Select(pair => pair.rows).ToList();
            }

            ChordsTableRenderer.Render(chords, placements, k, minNotes, effectiveMaxNotes, truncated, noMinorSeconds, allowMaj7, noTritones, allowDim, lcmOnly, maxLcm, explicitPlacements);
            return 0;
        });

        var tableCommand = new Command("table", "Console-table output commands.");
        tableCommand.Add(goodFractionsCommand);
        tableCommand.Add(lcmFamiliesCommand);
        tableCommand.Add(binOverlapsCommand);
        tableCommand.Add(octaveSweepCommand);
        tableCommand.Add(ktetCutoffsCommand);
        tableCommand.Add(keySweepCommand);
        tableCommand.Add(placementCommand);
        tableCommand.Add(renormalizationsCommand);
        tableCommand.Add(familyOverlapCommand);
        tableCommand.Add(supersetsCommand);
        tableCommand.Add(superpositionsCommand);
        tableCommand.Add(chordMelodyCommand);
        tableCommand.Add(progressionCommand);
        tableCommand.Add(compositeScalesCommand);
        tableCommand.Add(voicingsCommand);
        tableCommand.Add(subsetsCommand);
        tableCommand.Add(chordsCommand);

        var modeOption = new Option<string>("--mode")
        {
            Description = "Output mode: 'full' (one node per family) or 'collapsed' (one node per iso class).",
            DefaultValueFactory = _ => "full",
        };
        modeOption.AcceptOnlyFromAmong("full", "collapsed");

        var clusterToleranceOption = new Option<double>("--cluster-tolerance")
        {
            Description = "Bin radius c allowed when snapping renormalized images to good fractions. 0 = exact only (default); 1/161 ≈ 0.00621 (the syntonic comma, = HearingConstants.MaxUniqueStandardBinRadius) admits e.g. lcm 18 → 24@10.",
            DefaultValueFactory = _ => 0.0,
        };

        var graphLcmFamiliesCommand = new Command(
            "lcm-families",
            "Emit a Mermaid graph of subset/isomorphism/renormalized-subset relationships between LCM families.");
        graphLcmFamiliesCommand.Add(maxSizeOption);
        graphLcmFamiliesCommand.Add(maxPrimeOption);
        graphLcmFamiliesCommand.Add(maxLcmOption);
        graphLcmFamiliesCommand.Add(modeOption);
        graphLcmFamiliesCommand.Add(clusterToleranceOption);
        graphLcmFamiliesCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var mode = parse.GetValue(modeOption) ?? "full";
            var clusterTolerance = parse.GetValue(clusterToleranceOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }
            if (maxLcm < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]");
                return 1;
            }
            if (clusterTolerance < 0)
            {
                AnsiConsole.MarkupLine("[red]--cluster-tolerance must be ≥ 0.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var relations = FamilyRelations.Compute(families, fractions, clusterTolerance);
            var clustered = clusterTolerance > 0;

            string markdown;
            string fileName;
            if (mode == "collapsed")
            {
                markdown = LcmFamilyGraphRenderer.RenderCollapsed(families, relations, maxSize, maxPrime, maxLcm);
                fileName = clustered ? "lcm-families-collapsed-clustered.md" : "lcm-families-collapsed.md";
            }
            else
            {
                markdown = LcmFamilyGraphRenderer.Render(families, relations, maxSize, maxPrime, maxLcm);
                fileName = clustered ? "lcm-families-clustered.md" : "lcm-families.md";
            }

            var outputDir = Path.Combine("output", "graphs");
            Directory.CreateDirectory(outputDir);
            var outputPath = Path.Combine(outputDir, fileName);
            File.WriteAllText(outputPath, markdown);

            AnsiConsole.WriteLine(Path.GetFullPath(outputPath));
            return 0;
        });

        var placementGraphModeOption = new Option<string>("--mode")
        {
            Description = "Output mode: 'placement' (root placement + its directly adjacent supersets), 'extended' (the root's full up-set of containing placements), or 'shape' (all shapes and their 18 direct-adjacency relationships).",
            DefaultValueFactory = _ => "placement",
        };
        placementGraphModeOption.AcceptOnlyFromAmong("placement", "extended", "shape");

        var placementGraphLcmOption = new Option<int>("--lcm")
        {
            Description = "LCM of the root family for 'placement' / 'extended' modes (ignored in 'shape'). Default 1 (the tonic).",
            DefaultValueFactory = _ => 1,
        };
        var placementGraphAtOption = new Option<int>("--at")
        {
            Description = "Anchor key of the root placement for 'placement' / 'extended' modes (ignored in 'shape'). Default 0.",
            DefaultValueFactory = _ => 0,
        };
        var placementGraphShowIsomorphismsOption = new Option<bool>("--show-isomorphisms")
        {
            Description = "In 'placement' / 'extended' modes, append each node's keyboard-coincident (isomorphic) placements with `≅` (e.g. 4@8 ≅ 3@3). Default off — each node shows a single representative. Ignored in 'shape' mode.",
        };

        var graphPlacementCommand = new Command(
            "placement",
            "Emit a Mermaid placement graph: a placement and its directly adjacent placements (cover relation over k-tet key-set containment), the root's full up-set, or the shape-collapsed graph of all direct-adjacency relationships.");
        graphPlacementCommand.Add(maxSizeOption);
        graphPlacementCommand.Add(maxPrimeOption);
        graphPlacementCommand.Add(maxLcmOption);
        graphPlacementCommand.Add(ktetOption);
        graphPlacementCommand.Add(placementGraphModeOption);
        graphPlacementCommand.Add(placementGraphLcmOption);
        graphPlacementCommand.Add(placementGraphAtOption);
        graphPlacementCommand.Add(placementGraphShowIsomorphismsOption);
        graphPlacementCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var k = parse.GetValue(ktetOption);
            var mode = parse.GetValue(placementGraphModeOption) ?? "placement";
            var lcm = parse.GetValue(placementGraphLcmOption);
            var at = parse.GetValue(placementGraphAtOption);
            var showIsomorphisms = parse.GetValue(placementGraphShowIsomorphismsOption);

            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (k < 1) { AnsiConsole.MarkupLine("[red]--ktet must be ≥ 1.[/]"); return 1; }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var nodes = PlacementGraph.BuildUniverse(families, k);
            var edges = PlacementGraph.CoverEdges(nodes);

            string markdown;
            string fileName;
            if (mode == "shape")
            {
                var (shapes, shapeEdges) = PlacementGraph.ShapeGraph(nodes, edges, k);
                markdown = PlacementGraphRenderer.RenderShapeGraph(shapes, shapeEdges, maxSize, maxPrime, maxLcm, k);
                fileName = "placement-shape.md";
            }
            else
            {
                var rootFamily = families.FirstOrDefault(f => f.Lcm == lcm);
                if (rootFamily.Fractions is null)
                {
                    AnsiConsole.MarkupLine($"[red]No LCM family {lcm} within --max-lcm {maxLcm}.[/]");
                    return 1;
                }
                var normalizedAt = ((at % k) + k) % k;
                var rootKeys = Placements.Compute(rootFamily, normalizedAt, k).Keys;
                var rootIndex = PlacementGraph.FindNode(nodes, rootKeys);
                if (rootIndex < 0)
                {
                    AnsiConsole.MarkupLine($"[red]Could not locate placement {lcm}@{normalizedAt} in the universe.[/]");
                    return 1;
                }

                if (mode == "extended")
                {
                    var scope = PlacementGraph.UpSet(nodes, rootKeys);
                    markdown = PlacementGraphRenderer.RenderScoped(
                        $"Extended Placement Graph — {lcm}@{normalizedAt}",
                        nodes, edges, scope, maxSize, maxPrime, maxLcm, k, showIsomorphisms);
                    fileName = $"placement-extended-{lcm}@{normalizedAt}.md";
                }
                else
                {
                    var scope = PlacementGraph.PlacementScope(edges, rootIndex);
                    markdown = PlacementGraphRenderer.RenderScoped(
                        $"Placement Graph — {lcm}@{normalizedAt}",
                        nodes, edges, scope, maxSize, maxPrime, maxLcm, k, showIsomorphisms);
                    fileName = $"placement-{lcm}@{normalizedAt}.md";
                }
            }

            var outputDir = Path.Combine("output", "graphs");
            Directory.CreateDirectory(outputDir);
            var outputPath = Path.Combine(outputDir, fileName);
            File.WriteAllText(outputPath, markdown);

            AnsiConsole.WriteLine(Path.GetFullPath(outputPath));
            return 0;
        });

        var graphCommand = new Command("graph", "Graph-output commands (Mermaid).");
        graphCommand.Add(graphLcmFamiliesCommand);
        graphCommand.Add(graphPlacementCommand);

        var lcmOption = new Option<int>("--lcm")
        {
            Description = "LCM (wave pattern length) of the family to plot.",
            Required = true,
        };
        var samplesPerPeriodOption = new Option<int>("--samples-per-period")
        {
            Description = "Plot samples per reference period (smoothness).",
            DefaultValueFactory = _ => 200,
        };
        var plotModeOption = new Option<string>("--mode")
        {
            Description = "What to plot: 'all' (default), 'sum', 'constituents', or 'difference' (requires --subset-lcm).",
            DefaultValueFactory = _ => "all",
        };
        plotModeOption.AcceptOnlyFromAmong("all", "sum", "constituents", "difference");

        var subsetLcmOption = new Option<int?>("--subset-lcm")
        {
            Description = "Optional LCM K of a literal-subset family to highlight inside the parent plot. K must divide --lcm.",
            DefaultValueFactory = _ => null,
        };
        var differenceOnlyOption = new Option<bool>("--difference-only")
        {
            Description = "With --mode difference, plot only the residual (no parent / subset reference sums).",
            DefaultValueFactory = _ => false,
        };

        var plotLcmFamiliesCommand = new Command(
            "lcm-families",
            "Plot in-phase sine waves for the fractions of a given LCM family, with their superposition.");
        plotLcmFamiliesCommand.Add(maxSizeOption);
        plotLcmFamiliesCommand.Add(maxPrimeOption);
        plotLcmFamiliesCommand.Add(lcmOption);
        plotLcmFamiliesCommand.Add(samplesPerPeriodOption);
        plotLcmFamiliesCommand.Add(plotModeOption);
        plotLcmFamiliesCommand.Add(subsetLcmOption);
        plotLcmFamiliesCommand.Add(differenceOnlyOption);
        plotLcmFamiliesCommand.SetAction(parse =>
        {
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var lcm = parse.GetValue(lcmOption);
            var samplesPerPeriod = parse.GetValue(samplesPerPeriodOption);
            var modeString = parse.GetValue(plotModeOption) ?? "all";
            var subsetLcm = parse.GetValue(subsetLcmOption);
            var differenceOnly = parse.GetValue(differenceOnlyOption);

            if (maxSize < 1)
            {
                AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]");
                return 1;
            }
            if (maxPrime < 2)
            {
                AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]");
                return 1;
            }
            if (lcm < 1)
            {
                AnsiConsole.MarkupLine("[red]--lcm must be ≥ 1.[/]");
                return 1;
            }
            if (samplesPerPeriod < 1)
            {
                AnsiConsole.MarkupLine("[red]--samples-per-period must be ≥ 1.[/]");
                return 1;
            }

            var mode = modeString switch
            {
                "sum" => PlotMode.Sum,
                "constituents" => PlotMode.Constituents,
                "difference" => PlotMode.Difference,
                _ => PlotMode.All,
            };

            if (mode == PlotMode.Difference && subsetLcm is null)
            {
                AnsiConsole.MarkupLine("[red]--mode difference requires --subset-lcm.[/]");
                return 1;
            }
            if (differenceOnly && mode != PlotMode.Difference)
            {
                AnsiConsole.MarkupLine("[red]--difference-only is only valid with --mode difference.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, lcm);
            var family = families.FirstOrDefault(f => f.Lcm == lcm);
            if (family.Fractions is null || family.Fractions.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]No LCM family exists at L={lcm} under --max-size {maxSize} / --max-prime {maxPrime}. Try raising them.[/]");
                return 1;
            }

            LcmFamily? subFamily = null;
            if (subsetLcm is { } k)
            {
                if (k < 1)
                {
                    AnsiConsole.MarkupLine("[red]--subset-lcm must be ≥ 1.[/]");
                    return 1;
                }
                if (lcm % k != 0)
                {
                    AnsiConsole.MarkupLine($"[red]--subset-lcm {k} must divide --lcm {lcm} (literal subsets require K | N).[/]");
                    return 1;
                }
                var found = families.FirstOrDefault(f => f.Lcm == k);
                if (found.Fractions is null || found.Fractions.Count == 0)
                {
                    AnsiConsole.MarkupLine($"[red]No LCM family exists at L={k} under --max-size {maxSize} / --max-prime {maxPrime}.[/]");
                    return 1;
                }
                subFamily = found;
            }

            var outputDir = Path.Combine("output", "plots");
            Directory.CreateDirectory(outputDir);
            var modeSlug = mode == PlotMode.Difference && differenceOnly ? "difference-only" : modeString;
            var baseName = mode == PlotMode.All
                ? $"lcm-family-{lcm}"
                : $"lcm-family-{lcm}-{modeSlug}";
            var fileName = subFamily is null
                ? $"{baseName}.png"
                : $"{baseName}-sub{subFamily.Value.Lcm}.png";
            var outputPath = Path.Combine(outputDir, fileName);
            LcmFamilyWaveformRenderer.Render(family, outputPath, samplesPerPeriod, mode, subFamily, differenceOnly);

            AnsiConsole.WriteLine(Path.GetFullPath(outputPath));
            return 0;
        });

        var plotCommand = new Command("plot", "Plot-output commands (PNG).");
        plotCommand.Add(plotLcmFamiliesCommand);

        // analyze midi — discretize a MIDI file onto an onset-quantized grid and map each chunk's
        // sounding pitch-class key-set onto the derived LCM-family placements and named scales.
        var analyzeInputOption = new Option<string>("--input")
        {
            Description = "Path to the MIDI file to analyze.",
            Required = true,
        };
        var analyzeSubdivisionOption = new Option<int>("--subdivision")
        {
            Description = "Grid slots per quarter note (1 = quarters, 2 = eighths, 4 = sixteenths, …).",
            DefaultValueFactory = _ => 4,
        };
        var analyzeMergeRepeatsOption = new Option<bool>("--merge-repeats")
        {
            Description = "Fold runs of time-adjacent slots sharing an identical key-set into one chunk (where the harmony changes).",
            DefaultValueFactory = _ => true,
        };
        var analyzeMaxChunksOption = new Option<int>("--max-chunks")
        {
            Description = "Abort if the discretization yields more than this many chunks (guards huge tables). Measured against the --from/--to window when one is given.",
            DefaultValueFactory = _ => 256,
        };
        var analyzeFromOption = new Option<int>("--from")
        {
            Description = "Window: first chunk to show (0-based, inclusive, matches the # column). Everything (main table, segments, bridges) is computed window-locally on chunks --from…--to. Default 0.",
            DefaultValueFactory = _ => 0,
        };
        var analyzeToOption = new Option<int>("--to")
        {
            Description = "Window: last chunk to show (0-based, inclusive). -1 = run to the last chunk; values past the end clamp. Default -1. Original chunk numbers are preserved, so windows compose and are stable to reference.",
            DefaultValueFactory = _ => -1,
        };
        var analyzeBridgesOption = new Option<bool>("--bridges")
        {
            Description = "Also emit a chunk-bridges table: for each consecutive chunk pair, the progression category (superset / subset / both / neither) and bridges between their key-sets. Reading the Superset column top-to-bottom surfaces the progression loop a per-chunk list hides. Default off.",
            DefaultValueFactory = _ => false,
        };
        var analyzeMinSubsetNotesOption = new Option<int>("--min-subset-notes")
        {
            Description = "Bridges only (--bridges): minimum keys a placement must have to serve as a shared bridge subset S in a placement walk. Default 4 (a substantial 18/8 parent, matching table composite-scales); lower to 2 to allow dyad bridges.",
            DefaultValueFactory = _ => 4,
        };
        var analyzeCollapseIsomorphicOption = new Option<bool>("--collapse-isomorphic")
        {
            Description = "Bridges only (--bridges): declutter bridge labels by relabelling each placement to the representative of its key set (power-of-2 LCM preferred, then lowest LCM, then anchor) and deduping. Categories unaffected. Default off.",
            DefaultValueFactory = _ => false,
        };
        var analyzePoolMaximalOption = new Option<bool>("--pool-maximal")
        {
            Description = "Bridges only (--bridges): declutter bridge labels by keeping only the maximal containing placements and maximal shared subsets. Lossless for existence, so categories unaffected. Default off.",
            DefaultValueFactory = _ => false,
        };
        var analyzeNameCompositesOption = new Option<bool>("--name-composites")
        {
            Description = "Bridges only (--bridges / --segment-bridges): label *form* only — it does not change which bridges appear. On: subset bridges are named by the composite scale of each bridge (the stable union P_A ∪ P_B matched against the named-scale catalog as {Name}@{Anchor}, collapsing the dyad explosion since the union ignores which S was chosen), and (when --escalate) the ↑ escalation hosts read as shorthand scale names. Off (default): subset bridges keep their raw P_A·S·P_B triplets and ↑ escalation hosts (if shown) read as raw constituents. Whether ↑ escalation rows appear at all is controlled by --escalate, not this flag.",
            DefaultValueFactory = _ => false,
        };
        var analyzePlacementsOption = new Option<bool>("--placements")
        {
            Description = "Also show the Placements column: the LCM-family placements containing each chunk's key-set (isomorphic-collapsed, capped). Default off — scales only.",
            DefaultValueFactory = _ => false,
        };
        var analyzeStablePlacementsOption = new Option<bool>("--stable-placements")
        {
            Description = "Placements only (--placements / --segments / --reaper): show placements in stable form — drop an unstable lcm-15 / lcm-20 placement when its collapsing key is sounding in the chunk (it has collapsed onto a simpler lcm-24 pattern), and label the surviving lcm-15 / lcm-20 placements in stable form (15s@ / 20s@, the stable-form marker). Affects the Placements column, placement segments, and Reaper markers. Default off.",
            DefaultValueFactory = _ => false,
        };
        var analyzeSegmentsOption = new Option<bool>("--segments")
        {
            Description = "Also emit two fewest-contiguous-segments tables (one for scales, one for placements): greedily partition the chunk timeline into the fewest maximal runs each explainable by one shared scale/placement. The longest row is the longest unbroken chain of a single label; the row count is the minimum segmentation. Default off.",
            DefaultValueFactory = _ => false,
        };
        var analyzeReaperOption = new Option<bool>("--reaper")
        {
            Description = "Also write a Reaper region/marker CSV (scale segments as regions, placement segments as markers) to output/reaper/ and print the path; import it via Reaper's Region/Marker Manager (right-click → Import region/marker set…) to view the segments aligned to the MIDI notes. Default off.",
            DefaultValueFactory = _ => false,
        };
        var analyzeSegmentBridgesOption = new Option<bool>("--segment-bridges")
        {
            Description = "Also emit two segment-bridges tables (scale and placement): like --bridges but between consecutive segments, using each segment's union of sounding keys as its chord. Surfaces cross-segment loops a per-chunk list hides (e.g. an 8@4-segment ↔ 15@11-segment alternation). Honours --min-subset-notes / --collapse-isomorphic / --pool-maximal / --name-composites / --escalate. Default off.",
            DefaultValueFactory = _ => false,
        };
        var analyzeEscalateOption = new Option<bool>("--escalate")
        {
            Description = "Bridges only (--bridges / --segment-bridges): show ↑ escalation rows for a Neither move that no placement bridges — the hosting composite / named scales that carry it one layer up. Default off (Neither renders —). --name-composites then only chooses how the ↑ hosts read: shorthand scale names vs raw P_A·S·P_B constituents.",
            DefaultValueFactory = _ => false,
        };

        var analyzeMidiCommand = new Command(
            "midi",
            "Discretize a MIDI file onto an onset-quantized grid and, per chunk, list the LCM-family placements and named scales containing the sounding pitch-class key-set. A chunk's harmonic identity is its key-set plus those containments — no traditional chord names.");
        analyzeMidiCommand.Add(analyzeInputOption);
        analyzeMidiCommand.Add(analyzeSubdivisionOption);
        analyzeMidiCommand.Add(analyzeMergeRepeatsOption);
        analyzeMidiCommand.Add(analyzeMaxChunksOption);
        analyzeMidiCommand.Add(analyzeFromOption);
        analyzeMidiCommand.Add(analyzeToOption);
        analyzeMidiCommand.Add(analyzeBridgesOption);
        analyzeMidiCommand.Add(analyzeMinSubsetNotesOption);
        analyzeMidiCommand.Add(analyzeCollapseIsomorphicOption);
        analyzeMidiCommand.Add(analyzePoolMaximalOption);
        analyzeMidiCommand.Add(analyzeNameCompositesOption);
        analyzeMidiCommand.Add(analyzePlacementsOption);
        analyzeMidiCommand.Add(analyzeStablePlacementsOption);
        analyzeMidiCommand.Add(analyzeSegmentsOption);
        analyzeMidiCommand.Add(analyzeReaperOption);
        analyzeMidiCommand.Add(analyzeSegmentBridgesOption);
        analyzeMidiCommand.Add(analyzeEscalateOption);
        analyzeMidiCommand.Add(maxSizeOption);
        analyzeMidiCommand.Add(maxPrimeOption);
        analyzeMidiCommand.Add(maxLcmOption);
        analyzeMidiCommand.Add(ktetOption);
        analyzeMidiCommand.SetAction(parse =>
        {
            var input = parse.GetValue(analyzeInputOption) ?? string.Empty;
            var subdivision = parse.GetValue(analyzeSubdivisionOption);
            var mergeRepeats = parse.GetValue(analyzeMergeRepeatsOption);
            var maxChunks = parse.GetValue(analyzeMaxChunksOption);
            var from = parse.GetValue(analyzeFromOption);
            var to = parse.GetValue(analyzeToOption);
            var bridges = parse.GetValue(analyzeBridgesOption);
            var minSubsetNotes = parse.GetValue(analyzeMinSubsetNotesOption);
            var collapseIsomorphic = parse.GetValue(analyzeCollapseIsomorphicOption);
            var poolMaximal = parse.GetValue(analyzePoolMaximalOption);
            var nameComposites = parse.GetValue(analyzeNameCompositesOption);
            var escalate = parse.GetValue(analyzeEscalateOption);
            var showPlacements = parse.GetValue(analyzePlacementsOption);
            var stablePlacements = parse.GetValue(analyzeStablePlacementsOption);
            var showSegments = parse.GetValue(analyzeSegmentsOption);
            var writeReaper = parse.GetValue(analyzeReaperOption);
            var showSegmentBridges = parse.GetValue(analyzeSegmentBridgesOption);
            var maxSize = parse.GetValue(maxSizeOption);
            var maxPrime = parse.GetValue(maxPrimeOption);
            var maxLcm = parse.GetValue(maxLcmOption);
            var k = parse.GetValue(ktetOption);

            if (!File.Exists(input)) { AnsiConsole.MarkupLine($"[red]Input file not found: {input}[/]"); return 1; }
            if (subdivision < 1) { AnsiConsole.MarkupLine("[red]--subdivision must be ≥ 1.[/]"); return 1; }
            if (maxChunks < 1) { AnsiConsole.MarkupLine("[red]--max-chunks must be ≥ 1.[/]"); return 1; }
            if (from < 0) { AnsiConsole.MarkupLine("[red]--from must be ≥ 0.[/]"); return 1; }
            if (to >= 0 && to < from) { AnsiConsole.MarkupLine("[red]--to must be ≥ --from (or -1 for the last chunk).[/]"); return 1; }
            if (maxSize < 1) { AnsiConsole.MarkupLine("[red]--max-size must be ≥ 1.[/]"); return 1; }
            if (maxPrime < 2) { AnsiConsole.MarkupLine("[red]--max-prime must be ≥ 2.[/]"); return 1; }
            if (maxLcm < 1) { AnsiConsole.MarkupLine("[red]--max-lcm must be ≥ 1.[/]"); return 1; }
            if (minSubsetNotes < 1) { AnsiConsole.MarkupLine("[red]--min-subset-notes must be ≥ 1.[/]"); return 1; }
            if (k != 12) { AnsiConsole.MarkupLine("[red]--ktet must be 12 (composite scales are a 12-tet concept).[/]"); return 1; }

            IReadOnlyList<NoteEvent> events;
            int ticksPerQuarter;
            IReadOnlyList<(long Tick, long MicrosecondsPerQuarter)> tempo;
            try
            {
                (events, ticksPerQuarter, tempo) = MidiFileReader.Read(input);
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to read MIDI file: {Markup.Escape(ex.Message)}[/]");
                return 1;
            }

            if (events.Count == 0) { AnsiConsole.MarkupLine("[red]No notes found in the MIDI file.[/]"); return 1; }

            var chunks = SongAnalysis.Chunk(events, ticksPerQuarter, subdivision, mergeRepeats);

            var totalChunks = chunks.Count;
            if (from >= totalChunks)
            {
                AnsiConsole.MarkupLine($"[red]--from {from} is past the last chunk ({totalChunks - 1}).[/]");
                return 1;
            }
            var windowEnd = to < 0 ? totalChunks - 1 : Math.Min(to, totalChunks - 1);
            if (from > 0 || windowEnd < totalChunks - 1)
            {
                chunks = chunks.Skip(from).Take(windowEnd - from + 1).ToList();
                AnsiConsole.MarkupLine($"Showing chunks {from}–{windowEnd} of {totalChunks}.");
            }

            if (chunks.Count > maxChunks)
            {
                AnsiConsole.MarkupLine(
                    $"[red]{chunks.Count} chunks exceeds --max-chunks ({maxChunks}). Try a coarser --subdivision, keep --merge-repeats on, raise --max-chunks, or use a smaller file.[/]");
                return 1;
            }

            var fractions = GoodFractions.Enumerate(maxSize, maxPrime);
            var families = LcmFamilies.Compute(fractions, maxLcm);
            var analyses = SongAnalysis.Analyze(chunks, families, minSubsetNotes, collapseIsomorphic, poolMaximal, k);

            SongAnalysisTableRenderer.Render(analyses, k, subdivision, mergeRepeats, showPlacements, stablePlacements, nameComposites);

            if (showSegments || writeReaper || showSegmentBridges)
            {
                var scaleLabels = analyses.Select(a => SongAnalysis.ScaleLabels(a, nameComposites, k)).ToList();
                var placementLabels = analyses.Select(a => SongAnalysis.PlacementLabels(a, stablePlacements, k)).ToList();
                var scaleSegments = SongAnalysis.GreedySegments(chunks, scaleLabels);
                var placementSegments = SongAnalysis.GreedySegments(chunks, placementLabels);

                if (showSegments)
                {
                    SongAnalysisTableRenderer.RenderSegments("scale segments", scaleSegments, chunks.Count);
                    SongAnalysisTableRenderer.RenderSegments("placement segments", placementSegments, chunks.Count);
                }

                if (writeReaper)
                {
                    var stem = Path.GetFileNameWithoutExtension(input);
                    var csvPath = Path.Combine("output", "reaper", $"{stem}-segments.csv");
                    var csv = ReaperMarkerCsv.Build(scaleSegments, placementSegments, ticksPerQuarter, tempo);
                    ReaperMarkerCsv.Write(csvPath, csv);
                    AnsiConsole.MarkupLine($"[green]Wrote Reaper region/marker CSV:[/] {Markup.Escape(Path.GetFullPath(csvPath))}");
                }

                if (showSegmentBridges)
                {
                    var scaleSegBridges = SongAnalysis.ScaleSegmentBridges(
                        chunks, scaleSegments, families, minSubsetNotes, collapseIsomorphic, poolMaximal, nameComposites, escalate, k);
                    var placeSegBridges = SongAnalysis.SegmentBridges(
                        chunks, placementSegments, families, minSubsetNotes, collapseIsomorphic, poolMaximal, nameComposites, escalate, k);
                    SongAnalysisTableRenderer.RenderBridges(
                        scaleSegBridges, minSubsetNotes, nameComposites, escalate, title: "scale segment bridges", indexPrefix: "seg");
                    SongAnalysisTableRenderer.RenderBridges(
                        placeSegBridges, minSubsetNotes, nameComposites, escalate, title: "placement segment bridges", indexPrefix: "seg");
                }
            }

            if (bridges)
            {
                var chunkBridges = SongAnalysis.Bridges(
                    chunks, families, minSubsetNotes, collapseIsomorphic, poolMaximal, nameComposites, escalate, k);
                SongAnalysisTableRenderer.RenderBridges(chunkBridges, minSubsetNotes, nameComposites, escalate);
            }

            return 0;
        });

        var analyzeCommand = new Command("analyze", "Analyze external input files against the derived theory.");
        analyzeCommand.Add(analyzeMidiCommand);

        var root = new RootCommand("Melodroid — music research from first principles.");
        root.Add(tableCommand);
        root.Add(graphCommand);
        root.Add(plotCommand);
        root.Add(analyzeCommand);

        return root.Parse(args).Invoke();
    }
}
