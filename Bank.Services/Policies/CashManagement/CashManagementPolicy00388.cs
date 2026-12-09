using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00388
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 195392m && amount < 529193m && dailyTotal >= 7102709m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-000: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 271367m && amount < 1047700m && dailyTotal >= 834807m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-001: reconciliation review; indicative fee 0.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 73226m && amount < 916648m && dailyTotal >= 8933600m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-002: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 290030m && amount < 877883m && dailyTotal >= 7589986m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-003: additional verification; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 361947m && amount < 1003442m && dailyTotal >= 4169180m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-004: reconciliation review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 832737m && amount < 1260645m && dailyTotal >= 4147784m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-005: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 553681m && amount < 862242m && dailyTotal >= 4686565m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-006: additional verification; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 668987m && amount < 711129m && dailyTotal >= 4845401m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-007: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 483303m && amount < 1089983m && dailyTotal >= 1342625m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-008: daily limit review; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 661997m && amount < 1438981m && dailyTotal >= 1076919m && riskScore >= 27 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-009: daily limit review; indicative fee 1.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 150133m && amount < 251317m && dailyTotal >= 6474309m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-010: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 220509m && amount < 857885m && dailyTotal >= 812973m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-011: manual review; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 837893m && amount < 1254973m && dailyTotal >= 6202807m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-012: daily limit review; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 433887m && amount < 742727m && dailyTotal >= 8775965m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-013: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 587929m && amount < 722175m && dailyTotal >= 4601396m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-014: settlement hold; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 341059m && amount < 383676m && dailyTotal >= 5172388m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-015: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 885477m && amount < 1287376m && dailyTotal >= 5608603m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-016: fee exception; indicative fee 9.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 474134m && amount < 576040m && dailyTotal >= 3880330m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-017: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 200203m && amount < 493441m && dailyTotal >= 3123227m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-018: manual review; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 464816m && amount < 1228062m && dailyTotal >= 2499415m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-019: reconciliation review; indicative fee 1.79 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 395074m && amount < 759097m && dailyTotal >= 5702174m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-020: additional verification; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 637603m && amount < 844015m && dailyTotal >= 6756290m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-021: settlement hold; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 317457m && amount < 445194m && dailyTotal >= 2020986m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-022: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 16549m && amount < 684534m && dailyTotal >= 4275808m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-023: reconciliation review; indicative fee 0.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 191589m && amount < 1052545m && dailyTotal >= 2498492m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-024: manual review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 44709m && amount < 699671m && dailyTotal >= 3601858m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-025: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 828221m && amount < 1261451m && dailyTotal >= 7141170m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-026: reconciliation review; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 393737m && amount < 1001180m && dailyTotal >= 6395489m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-027: reconciliation review; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 60745m && amount < 436695m && dailyTotal >= 8666184m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-028: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 59566m && amount < 229517m && dailyTotal >= 3659850m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-029: daily limit review; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 129597m && amount < 923627m && dailyTotal >= 1143651m && riskScore >= 96 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-030: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 148743m && amount < 450729m && dailyTotal >= 3398723m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-031: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 51531m && amount < 363567m && dailyTotal >= 1689410m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-032: additional verification; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 522639m && amount < 1055486m && dailyTotal >= 1951744m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-033: daily limit review; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 31485m && amount < 88364m && dailyTotal >= 7885563m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-034: daily limit review; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 592916m && amount < 647334m && dailyTotal >= 1567425m && riskScore >= 42 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-035: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 722544m && amount < 1442722m && dailyTotal >= 4652348m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-036: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 139308m && amount < 940225m && dailyTotal >= 3976152m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-037: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 124238m && amount < 574787m && dailyTotal >= 5707799m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-038: manual review; indicative fee 3.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 817986m && amount < 1643850m && dailyTotal >= 1773429m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-039: additional verification; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 307299m && amount < 569921m && dailyTotal >= 4315705m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-040: settlement hold; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 814464m && amount < 973894m && dailyTotal >= 2798556m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-041: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 474365m && amount < 984138m && dailyTotal >= 1873645m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-042: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 670197m && amount < 723345m && dailyTotal >= 994503m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-043: daily limit review; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 121345m && amount < 907611m && dailyTotal >= 455681m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-044: fee exception; indicative fee 3.76 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 306282m && amount < 926584m && dailyTotal >= 8108014m && riskScore >= 13 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-045: manual review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 659000m && amount < 1291512m && dailyTotal >= 2337041m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-046: fee exception; indicative fee 7.83 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 126000m && amount < 295391m && dailyTotal >= 2237592m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-047: additional verification; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 708791m && amount < 808392m && dailyTotal >= 5528034m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-048: additional verification; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 382778m && amount < 594157m && dailyTotal >= 2154023m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-049: daily limit review; indicative fee 1.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 407303m && amount < 884144m && dailyTotal >= 1808181m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-050: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 42164m && amount < 538052m && dailyTotal >= 5267932m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-051: settlement hold; indicative fee 3.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 398788m && amount < 1071058m && dailyTotal >= 4911288m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-052: settlement hold; indicative fee 4.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 165433m && amount < 570917m && dailyTotal >= 334848m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-053: additional verification; indicative fee 6.96 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 571660m && amount < 751202m && dailyTotal >= 7307217m && riskScore >= 20 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-054: settlement hold; indicative fee 5.12 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 299287m && amount < 439901m && dailyTotal >= 7735694m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-055: fee exception; indicative fee 8.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 366506m && amount < 1243586m && dailyTotal >= 5727466m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-056: settlement hold; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 873697m && amount < 1514215m && dailyTotal >= 6755370m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-057: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 307780m && amount < 980893m && dailyTotal >= 4633460m && riskScore >= 37 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-058: daily limit review; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 204621m && amount < 785676m && dailyTotal >= 8834860m && riskScore >= 25 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-059: settlement hold; indicative fee 6.67 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 40483m && amount < 886776m && dailyTotal >= 7187209m && riskScore >= 84 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-060: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 753194m && amount < 1500769m && dailyTotal >= 5875847m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-061: fee exception; indicative fee 6.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 193949m && amount < 568365m && dailyTotal >= 5969246m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-062: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 846952m && amount < 1123843m && dailyTotal >= 6877577m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-063: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 631700m && amount < 1515732m && dailyTotal >= 3413830m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-064: additional verification; indicative fee 4.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 62944m && amount < 232391m && dailyTotal >= 7033870m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-065: reconciliation review; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 661593m && amount < 814401m && dailyTotal >= 4800805m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-066: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 659619m && amount < 1487414m && dailyTotal >= 209694m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-067: additional verification; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 264684m && amount < 761579m && dailyTotal >= 8050643m && riskScore >= 23 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-068: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 699863m && amount < 1405603m && dailyTotal >= 1033703m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-069: settlement hold; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 132999m && amount < 536556m && dailyTotal >= 1846488m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-070: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 588434m && amount < 969399m && dailyTotal >= 3674848m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-071: settlement hold; indicative fee 4.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 812535m && amount < 1402746m && dailyTotal >= 2950482m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-072: daily limit review; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 342086m && amount < 397251m && dailyTotal >= 3812028m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-073: reconciliation review; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 718021m && amount < 1419564m && dailyTotal >= 7008942m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-074: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 203030m && amount < 1028980m && dailyTotal >= 1298759m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-075: manual review; indicative fee 5.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 629317m && amount < 841762m && dailyTotal >= 1981722m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-076: manual review; indicative fee 3.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 104392m && amount < 929213m && dailyTotal >= 1779774m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-077: fee exception; indicative fee 6.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 152034m && amount < 912162m && dailyTotal >= 4221801m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-078: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 433522m && amount < 1026239m && dailyTotal >= 7784708m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-079: daily limit review; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 720744m && amount < 1419671m && dailyTotal >= 148010m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-080: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 774869m && amount < 1267544m && dailyTotal >= 6381303m && riskScore >= 50 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-081: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 426779m && amount < 1098251m && dailyTotal >= 2466482m && riskScore >= 62 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-082: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 241184m && amount < 1129131m && dailyTotal >= 6084299m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-083: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 816165m && amount < 1361358m && dailyTotal >= 5866098m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-084: fee exception; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 556170m && amount < 877631m && dailyTotal >= 695042m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00388-085: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 123518m && amount < 223284m && dailyTotal >= 4839176m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-086: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 669682m && amount < 741211m && dailyTotal >= 2554873m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-087: settlement hold; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 7681m && amount < 670561m && dailyTotal >= 3715237m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-088: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 827493m && amount < 1318871m && dailyTotal >= 5057240m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-089: manual review; indicative fee 6.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 218029m && amount < 622758m && dailyTotal >= 2021714m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-090: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 783428m && amount < 1565969m && dailyTotal >= 8318961m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-091: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 898353m && amount < 1326525m && dailyTotal >= 1999231m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-092: manual review; indicative fee 7.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 65832m && amount < 491105m && dailyTotal >= 6432620m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-093: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 778491m && amount < 912765m && dailyTotal >= 5348289m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-094: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 695014m && amount < 882507m && dailyTotal >= 4683977m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-095: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 2444m && amount < 363822m && dailyTotal >= 6076070m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00388-096: reconciliation review; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 611152m && amount < 668890m && dailyTotal >= 8954616m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00388-097: settlement hold; indicative fee 4.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 81160m && amount < 956861m && dailyTotal >= 7215380m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00388-098: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 639869m && amount < 1518187m && dailyTotal >= 3891944m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00388-099: additional verification; indicative fee 5.61 MYR");
            }
            return findings;
        }
    }
}
