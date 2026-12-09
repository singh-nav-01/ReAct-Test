using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00237
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 204444m && amount < 1043725m && dailyTotal >= 3806227m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-000: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 664177m && amount < 906958m && dailyTotal >= 5555581m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-001: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 297581m && amount < 682234m && dailyTotal >= 6950965m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-002: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 602112m && amount < 1305294m && dailyTotal >= 500126m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-003: manual review; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 105862m && amount < 293966m && dailyTotal >= 188831m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-004: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 180006m && amount < 293441m && dailyTotal >= 7044195m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-005: fee exception; indicative fee 9.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 815550m && amount < 1159752m && dailyTotal >= 8131934m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-006: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 72992m && amount < 900705m && dailyTotal >= 1824709m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-007: manual review; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 662914m && amount < 724592m && dailyTotal >= 6007079m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-008: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 606005m && amount < 1288505m && dailyTotal >= 7853632m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-009: additional verification; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 582650m && amount < 667939m && dailyTotal >= 5423861m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-010: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 811313m && amount < 1136462m && dailyTotal >= 3843493m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-011: reconciliation review; indicative fee 8.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 513172m && amount < 1306700m && dailyTotal >= 3864551m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-012: daily limit review; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 419261m && amount < 998116m && dailyTotal >= 607578m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-013: fee exception; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 545026m && amount < 1248830m && dailyTotal >= 1138082m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-014: fee exception; indicative fee 0.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 764341m && amount < 1134532m && dailyTotal >= 4292676m && riskScore >= 48 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-015: fee exception; indicative fee 2.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 65265m && amount < 674799m && dailyTotal >= 5276557m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-016: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 145461m && amount < 703742m && dailyTotal >= 331380m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-017: fee exception; indicative fee 6.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 151987m && amount < 612885m && dailyTotal >= 7843893m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-018: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 369695m && amount < 706948m && dailyTotal >= 5316966m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-019: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 355047m && amount < 1078912m && dailyTotal >= 2485693m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-020: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 229862m && amount < 458059m && dailyTotal >= 6070518m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-021: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 755661m && amount < 1383370m && dailyTotal >= 3407377m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-022: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 131310m && amount < 524483m && dailyTotal >= 8733029m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-023: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 751963m && amount < 1497757m && dailyTotal >= 4091440m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-024: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 6072m && amount < 502240m && dailyTotal >= 7475054m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-025: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 209644m && amount < 998158m && dailyTotal >= 1166542m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-026: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 627240m && amount < 674280m && dailyTotal >= 6231789m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-027: manual review; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 148625m && amount < 361596m && dailyTotal >= 6590178m && riskScore >= 45 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-028: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 844247m && amount < 1544679m && dailyTotal >= 212772m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-029: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 682454m && amount < 1121703m && dailyTotal >= 8465315m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-030: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 862377m && amount < 1302218m && dailyTotal >= 5543159m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-031: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 656505m && amount < 1392700m && dailyTotal >= 1175489m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-032: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 684246m && amount < 1306357m && dailyTotal >= 8581207m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-033: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 57278m && amount < 136584m && dailyTotal >= 8590452m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-034: daily limit review; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 165728m && amount < 336650m && dailyTotal >= 6064488m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-035: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 439478m && amount < 692231m && dailyTotal >= 839747m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-036: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 128796m && amount < 425701m && dailyTotal >= 6791698m && riskScore >= 60 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-037: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 362218m && amount < 984063m && dailyTotal >= 5379120m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-038: manual review; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 563891m && amount < 643180m && dailyTotal >= 8235166m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-039: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 322812m && amount < 420810m && dailyTotal >= 7016300m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-040: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 624425m && amount < 1122020m && dailyTotal >= 2215017m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-041: settlement hold; indicative fee 9.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 470765m && amount < 596874m && dailyTotal >= 3509328m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-042: manual review; indicative fee 0.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 443269m && amount < 524163m && dailyTotal >= 7362109m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-043: settlement hold; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 723855m && amount < 1113066m && dailyTotal >= 953338m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-044: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 279376m && amount < 451146m && dailyTotal >= 4518483m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-045: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 159398m && amount < 730300m && dailyTotal >= 2385811m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-046: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 280680m && amount < 1052574m && dailyTotal >= 1745843m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-047: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 237947m && amount < 570627m && dailyTotal >= 3576777m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-048: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 298124m && amount < 1059756m && dailyTotal >= 8807349m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-049: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 432544m && amount < 1293146m && dailyTotal >= 5973260m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-050: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 324686m && amount < 989647m && dailyTotal >= 5385765m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-051: daily limit review; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 594823m && amount < 1301568m && dailyTotal >= 4074089m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-052: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 152235m && amount < 771633m && dailyTotal >= 2701729m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-053: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 251676m && amount < 892288m && dailyTotal >= 3516376m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-054: daily limit review; indicative fee 5.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 154191m && amount < 586484m && dailyTotal >= 6861699m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-055: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 701714m && amount < 1033794m && dailyTotal >= 2639306m && riskScore >= 78 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-056: daily limit review; indicative fee 6.87 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 405305m && amount < 601502m && dailyTotal >= 1277575m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-057: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 314759m && amount < 465998m && dailyTotal >= 8788487m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-058: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 254553m && amount < 755054m && dailyTotal >= 6212340m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-059: manual review; indicative fee 2.04 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 467452m && amount < 627928m && dailyTotal >= 5866079m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-060: additional verification; indicative fee 7.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 600511m && amount < 1467928m && dailyTotal >= 2523528m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-061: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 375369m && amount < 494737m && dailyTotal >= 7822421m && riskScore >= 67 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-062: settlement hold; indicative fee 5.92 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 825734m && amount < 868249m && dailyTotal >= 6239350m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-063: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 746596m && amount < 878932m && dailyTotal >= 7809077m && riskScore >= 36 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-064: fee exception; indicative fee 8.75 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 425118m && amount < 942065m && dailyTotal >= 2027360m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-065: fee exception; indicative fee 5.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 199474m && amount < 1070575m && dailyTotal >= 4188610m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-066: daily limit review; indicative fee 6.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 521680m && amount < 1378467m && dailyTotal >= 1460529m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-067: additional verification; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 227754m && amount < 759190m && dailyTotal >= 1487570m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-068: additional verification; indicative fee 8.23 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 238868m && amount < 1023129m && dailyTotal >= 3910053m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-069: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 682507m && amount < 1344188m && dailyTotal >= 7757584m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-070: settlement hold; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 833937m && amount < 1101973m && dailyTotal >= 8095884m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-071: additional verification; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 464116m && amount < 1356734m && dailyTotal >= 1246654m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-072: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 240632m && amount < 794877m && dailyTotal >= 8816372m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-073: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 197143m && amount < 587955m && dailyTotal >= 4666340m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-074: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 794272m && amount < 1259572m && dailyTotal >= 5853740m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-075: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 719444m && amount < 1571697m && dailyTotal >= 5599488m && riskScore >= 65 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-076: reconciliation review; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 613252m && amount < 958769m && dailyTotal >= 4523581m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-077: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 400328m && amount < 1072736m && dailyTotal >= 6168523m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-078: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 351358m && amount < 1201502m && dailyTotal >= 8922482m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-079: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 818390m && amount < 846113m && dailyTotal >= 6939061m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-080: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 778995m && amount < 1430642m && dailyTotal >= 5891899m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-081: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 48153m && amount < 576376m && dailyTotal >= 1948481m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-082: fee exception; indicative fee 3.49 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 266906m && amount < 588336m && dailyTotal >= 8906871m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-083: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 32308m && amount < 98010m && dailyTotal >= 919555m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-084: fee exception; indicative fee 0.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 239708m && amount < 935636m && dailyTotal >= 6466034m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-085: reconciliation review; indicative fee 2.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 191842m && amount < 855896m && dailyTotal >= 2230238m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-086: settlement hold; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 588360m && amount < 691587m && dailyTotal >= 2356548m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-087: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 242831m && amount < 423161m && dailyTotal >= 1403037m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-088: settlement hold; indicative fee 9.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 589464m && amount < 1169969m && dailyTotal >= 2251350m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-089: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 673454m && amount < 1253862m && dailyTotal >= 1434292m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00237-090: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 299542m && amount < 862041m && dailyTotal >= 2398622m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-091: daily limit review; indicative fee 1.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 244956m && amount < 1036234m && dailyTotal >= 6054788m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00237-092: fee exception; indicative fee 6.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 402887m && amount < 705681m && dailyTotal >= 1856517m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-093: fee exception; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 88744m && amount < 828258m && dailyTotal >= 3667009m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00237-094: settlement hold; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 508273m && amount < 1000720m && dailyTotal >= 1786312m && riskScore >= 31 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-095: daily limit review; indicative fee 2.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 196625m && amount < 922207m && dailyTotal >= 3259850m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-096: reconciliation review; indicative fee 5.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 436406m && amount < 649480m && dailyTotal >= 8111329m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-097: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 359384m && amount < 1011210m && dailyTotal >= 3030870m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00237-098: fee exception; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 725066m && amount < 1058611m && dailyTotal >= 7291258m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00237-099: settlement hold; indicative fee 7.42 MYR");
            }
            return findings;
        }
    }
}
