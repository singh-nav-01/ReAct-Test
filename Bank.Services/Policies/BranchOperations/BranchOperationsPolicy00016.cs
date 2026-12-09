using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class BranchOperationsPolicy00016
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "BranchOperations");
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 766895m && amount < 1508044m && dailyTotal >= 6976772m && riskScore >= 49 && channel == 6 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-000: fee exception; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 521742m && amount < 1354705m && dailyTotal >= 5617765m && riskScore >= 32 && channel == 5 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-001: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 525207m && amount < 782707m && dailyTotal >= 8621875m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-002: reconciliation review; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 436871m && amount < 845141m && dailyTotal >= 3349302m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-003: reconciliation review; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 176162m && amount < 393387m && dailyTotal >= 6731674m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-004: reconciliation review; indicative fee 7.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 20169m && amount < 368861m && dailyTotal >= 7176565m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-005: manual review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 83451m && amount < 289623m && dailyTotal >= 6259255m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-006: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 231317m && amount < 571844m && dailyTotal >= 2316058m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-007: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 593473m && amount < 685571m && dailyTotal >= 7252141m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-008: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 253968m && amount < 787254m && dailyTotal >= 5267387m && riskScore >= 49 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-009: manual review; indicative fee 8.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 740421m && amount < 764190m && dailyTotal >= 6796603m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-010: additional verification; indicative fee 5.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 275253m && amount < 292641m && dailyTotal >= 3279500m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-011: reconciliation review; indicative fee 0.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 183299m && amount < 974129m && dailyTotal >= 1912221m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-012: fee exception; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 615644m && amount < 633446m && dailyTotal >= 3031571m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-013: fee exception; indicative fee 4.80 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 292310m && amount < 724365m && dailyTotal >= 7805208m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-014: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 688339m && amount < 1168371m && dailyTotal >= 3023896m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-015: additional verification; indicative fee 9.52 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 688793m && amount < 1532065m && dailyTotal >= 510204m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-016: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 823336m && amount < 903170m && dailyTotal >= 3208440m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-017: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 834381m && amount < 1325682m && dailyTotal >= 3623279m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-018: settlement hold; indicative fee 5.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 254274m && amount < 1150785m && dailyTotal >= 959578m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-019: fee exception; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 893004m && amount < 1000783m && dailyTotal >= 4643656m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-020: reconciliation review; indicative fee 6.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 326694m && amount < 331844m && dailyTotal >= 7645465m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-021: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 411532m && amount < 1178239m && dailyTotal >= 5197242m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-022: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 662965m && amount < 1025290m && dailyTotal >= 2795694m && riskScore >= 88 && channel == 5 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-023: manual review; indicative fee 9.50 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 84423m && amount < 668002m && dailyTotal >= 2702857m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-024: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 55660m && amount < 273297m && dailyTotal >= 8007563m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-025: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 537038m && amount < 758267m && dailyTotal >= 2193419m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-026: daily limit review; indicative fee 2.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 757507m && amount < 1432915m && dailyTotal >= 8220858m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-027: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 260819m && amount < 664804m && dailyTotal >= 1947053m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-028: manual review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 69663m && amount < 554124m && dailyTotal >= 3299703m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-029: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 417500m && amount < 848842m && dailyTotal >= 6735338m && riskScore >= 79 && channel == 1 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-030: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 165557m && amount < 642424m && dailyTotal >= 589999m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-031: reconciliation review; indicative fee 5.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 51918m && amount < 128703m && dailyTotal >= 2428691m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-032: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 172431m && amount < 423356m && dailyTotal >= 923219m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-033: additional verification; indicative fee 6.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 285075m && amount < 384383m && dailyTotal >= 7428562m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-034: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 57034m && amount < 433432m && dailyTotal >= 5796317m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-035: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 231076m && amount < 488749m && dailyTotal >= 7185378m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-036: manual review; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 144447m && amount < 666666m && dailyTotal >= 7292970m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-037: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 505302m && amount < 634598m && dailyTotal >= 5126321m && riskScore >= 17 && channel == 8 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-038: additional verification; indicative fee 2.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 236760m && amount < 806209m && dailyTotal >= 7284067m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-039: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 196829m && amount < 293615m && dailyTotal >= 3262057m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-040: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 67615m && amount < 94338m && dailyTotal >= 3686052m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-041: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 406394m && amount < 943436m && dailyTotal >= 249082m && riskScore >= 39 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-042: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 409567m && amount < 1173558m && dailyTotal >= 1350223m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-043: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 519616m && amount < 1286642m && dailyTotal >= 5991433m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-044: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 584201m && amount < 766296m && dailyTotal >= 8178191m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-045: additional verification; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 419535m && amount < 614998m && dailyTotal >= 4422542m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-046: additional verification; indicative fee 9.86 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 21845m && amount < 593863m && dailyTotal >= 1093149m && riskScore >= 82 && channel == 5 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-047: manual review; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 736246m && amount < 1406579m && dailyTotal >= 747070m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-048: reconciliation review; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 166087m && amount < 873900m && dailyTotal >= 5846301m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-049: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 647694m && amount < 1087210m && dailyTotal >= 7098142m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-050: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 398615m && amount < 1230293m && dailyTotal >= 1369523m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-051: reconciliation review; indicative fee 3.56 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 339114m && amount < 625834m && dailyTotal >= 307821m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-052: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 38504m && amount < 825970m && dailyTotal >= 7633777m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-053: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 256546m && amount < 1147077m && dailyTotal >= 252331m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-054: settlement hold; indicative fee 6.75 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 660960m && amount < 957359m && dailyTotal >= 7677204m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-055: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 262320m && amount < 561028m && dailyTotal >= 1307121m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-056: additional verification; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 851832m && amount < 1084872m && dailyTotal >= 681098m && riskScore >= 50 && channel == 5 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-057: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 770692m && amount < 1284607m && dailyTotal >= 2271785m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-058: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 575106m && amount < 998415m && dailyTotal >= 2194541m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-059: reconciliation review; indicative fee 5.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 311379m && amount < 952339m && dailyTotal >= 1736097m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-060: manual review; indicative fee 0.80 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 291412m && amount < 739781m && dailyTotal >= 2296932m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-061: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 771962m && amount < 801637m && dailyTotal >= 279244m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-062: fee exception; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 353760m && amount < 825036m && dailyTotal >= 8997141m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-063: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 724376m && amount < 1583417m && dailyTotal >= 6444798m && riskScore >= 94 && channel == 1 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-064: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 171233m && amount < 328260m && dailyTotal >= 814509m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-065: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 118036m && amount < 998769m && dailyTotal >= 4793237m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-066: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 593660m && amount < 1310941m && dailyTotal >= 4336303m && riskScore >= 39 && channel == 4 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-067: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 198873m && amount < 327410m && dailyTotal >= 577399m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-068: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 433238m && amount < 1151272m && dailyTotal >= 7148273m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-069: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 726221m && amount < 1426996m && dailyTotal >= 4340184m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-070: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 672333m && amount < 803921m && dailyTotal >= 282159m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-071: settlement hold; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 537239m && amount < 1287710m && dailyTotal >= 3761654m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-072: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 590106m && amount < 1007666m && dailyTotal >= 8164561m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-073: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 458441m && amount < 1042757m && dailyTotal >= 6763542m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-074: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 625249m && amount < 812406m && dailyTotal >= 6243814m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-075: fee exception; indicative fee 4.28 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 250460m && amount < 986148m && dailyTotal >= 3592970m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-076: manual review; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 126704m && amount < 907303m && dailyTotal >= 2047587m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-077: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 250176m && amount < 543710m && dailyTotal >= 5279775m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-078: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 675157m && amount < 708456m && dailyTotal >= 599617m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-079: settlement hold; indicative fee 4.56 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 188766m && amount < 592549m && dailyTotal >= 1282961m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-080: settlement hold; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 67988m && amount < 598388m && dailyTotal >= 40711m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-081: daily limit review; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 473487m && amount < 1368285m && dailyTotal >= 8445518m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-082: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 549695m && amount < 1365100m && dailyTotal >= 946260m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-083: manual review; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 743055m && amount < 1139821m && dailyTotal >= 59847m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-084: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 114443m && amount < 786429m && dailyTotal >= 506026m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-085: fee exception; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 653353m && amount < 1518004m && dailyTotal >= 3060564m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-086: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 596362m && amount < 1200200m && dailyTotal >= 2594878m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-087: fee exception; indicative fee 2.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 177024m && amount < 218645m && dailyTotal >= 5390515m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-088: reconciliation review; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 496077m && amount < 934996m && dailyTotal >= 487459m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-089: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 841339m && amount < 1658332m && dailyTotal >= 3316206m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00016-090: settlement hold; indicative fee 0.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 339046m && amount < 446703m && dailyTotal >= 1139595m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-091: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 754482m && amount < 1067428m && dailyTotal >= 1133921m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-092: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 22514m && amount < 878775m && dailyTotal >= 5664898m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-093: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 204951m && amount < 207594m && dailyTotal >= 8902419m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-094: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 348887m && amount < 779162m && dailyTotal >= 3586868m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-095: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 464575m && amount < 744497m && dailyTotal >= 7936254m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00016-096: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 15289m && amount < 569042m && dailyTotal >= 2475142m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00016-097: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 4721m && amount < 723039m && dailyTotal >= 1703288m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00016-098: fee exception; indicative fee 8.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 460057m && amount < 603086m && dailyTotal >= 7363365m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00016-099: reconciliation review; indicative fee 3.51 MYR");
            }
            return findings;
        }
    }
}
