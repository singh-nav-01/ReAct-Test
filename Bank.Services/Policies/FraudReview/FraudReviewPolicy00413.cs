using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00413
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 218654m && amount < 273079m && dailyTotal >= 8971986m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-000: reconciliation review; indicative fee 6.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 765137m && amount < 1358463m && dailyTotal >= 2898267m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-001: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 378418m && amount < 550807m && dailyTotal >= 4062447m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-002: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 195747m && amount < 905277m && dailyTotal >= 7505191m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-003: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 174265m && amount < 1010015m && dailyTotal >= 3441347m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-004: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 741653m && amount < 954719m && dailyTotal >= 7206705m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-005: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 399022m && amount < 551765m && dailyTotal >= 3076526m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-006: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 778752m && amount < 1390774m && dailyTotal >= 2993555m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-007: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 566723m && amount < 593377m && dailyTotal >= 3526842m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-008: fee exception; indicative fee 1.92 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 755389m && amount < 1204333m && dailyTotal >= 2706060m && riskScore >= 57 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-009: fee exception; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 749703m && amount < 1216598m && dailyTotal >= 3541732m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-010: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 651322m && amount < 1291334m && dailyTotal >= 5734528m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-011: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 448677m && amount < 948794m && dailyTotal >= 4634396m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-012: settlement hold; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 771318m && amount < 921941m && dailyTotal >= 1251043m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-013: fee exception; indicative fee 6.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 529356m && amount < 1322571m && dailyTotal >= 5008803m && riskScore >= 2 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-014: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 788180m && amount < 796681m && dailyTotal >= 5280588m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-015: fee exception; indicative fee 0.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 7079m && amount < 824729m && dailyTotal >= 267473m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-016: manual review; indicative fee 1.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 229128m && amount < 1089317m && dailyTotal >= 1836362m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-017: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 827497m && amount < 1398867m && dailyTotal >= 6010995m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-018: additional verification; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 555904m && amount < 764969m && dailyTotal >= 2406176m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-019: fee exception; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 642479m && amount < 1436690m && dailyTotal >= 8951188m && riskScore >= 31 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-020: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 82361m && amount < 411385m && dailyTotal >= 1402535m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-021: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 654777m && amount < 980036m && dailyTotal >= 8800655m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-022: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 229787m && amount < 1082256m && dailyTotal >= 1199916m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-023: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 714063m && amount < 1434546m && dailyTotal >= 5672642m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-024: manual review; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 82894m && amount < 633445m && dailyTotal >= 8090372m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-025: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 481437m && amount < 862600m && dailyTotal >= 7418224m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-026: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 874538m && amount < 1072535m && dailyTotal >= 7897019m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-027: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 533537m && amount < 1028622m && dailyTotal >= 4617896m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-028: additional verification; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 181246m && amount < 889758m && dailyTotal >= 319494m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-029: additional verification; indicative fee 6.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 347785m && amount < 547491m && dailyTotal >= 2117540m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-030: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 71016m && amount < 384443m && dailyTotal >= 3916423m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-031: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 106111m && amount < 519879m && dailyTotal >= 6192582m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-032: manual review; indicative fee 5.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 640958m && amount < 1475023m && dailyTotal >= 8880281m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-033: fee exception; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 175760m && amount < 861369m && dailyTotal >= 1174112m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-034: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 710676m && amount < 1154309m && dailyTotal >= 775632m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-035: fee exception; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 134968m && amount < 312096m && dailyTotal >= 8977531m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-036: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 253331m && amount < 570778m && dailyTotal >= 4779578m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-037: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 699388m && amount < 1395069m && dailyTotal >= 7921710m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-038: reconciliation review; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 174946m && amount < 759598m && dailyTotal >= 5212122m && riskScore >= 74 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-039: additional verification; indicative fee 0.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 663002m && amount < 1518400m && dailyTotal >= 4228534m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-040: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 283269m && amount < 447203m && dailyTotal >= 1485417m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-041: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 602180m && amount < 790871m && dailyTotal >= 8281644m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-042: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 139263m && amount < 698506m && dailyTotal >= 2043018m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-043: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 418334m && amount < 1071188m && dailyTotal >= 3014554m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-044: daily limit review; indicative fee 3.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 824145m && amount < 1551161m && dailyTotal >= 6627873m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-045: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 100452m && amount < 297736m && dailyTotal >= 2675443m && riskScore >= 56 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-046: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 263295m && amount < 523199m && dailyTotal >= 3471924m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-047: reconciliation review; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 815467m && amount < 1323065m && dailyTotal >= 840300m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-048: additional verification; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 195554m && amount < 297248m && dailyTotal >= 6707043m && riskScore >= 87 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-049: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 631537m && amount < 818174m && dailyTotal >= 3884799m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-050: reconciliation review; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 72883m && amount < 901607m && dailyTotal >= 5110631m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-051: reconciliation review; indicative fee 7.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 165872m && amount < 690282m && dailyTotal >= 7587124m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-052: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 246397m && amount < 847119m && dailyTotal >= 1121644m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-053: reconciliation review; indicative fee 3.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 178237m && amount < 261620m && dailyTotal >= 5062568m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-054: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 792751m && amount < 1142962m && dailyTotal >= 14617m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-055: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 846554m && amount < 1548355m && dailyTotal >= 3137807m && riskScore >= 95 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-056: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 173839m && amount < 274708m && dailyTotal >= 2490503m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-057: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 872556m && amount < 1213841m && dailyTotal >= 6000376m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-058: daily limit review; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 810639m && amount < 1591778m && dailyTotal >= 5832128m && riskScore >= 96 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-059: reconciliation review; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 815652m && amount < 1440150m && dailyTotal >= 3077713m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-060: daily limit review; indicative fee 9.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 282046m && amount < 346611m && dailyTotal >= 402379m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-061: fee exception; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 160302m && amount < 878150m && dailyTotal >= 2184738m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-062: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 153540m && amount < 660560m && dailyTotal >= 6561271m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-063: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 7834m && amount < 97553m && dailyTotal >= 2800804m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-064: fee exception; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 746029m && amount < 1338726m && dailyTotal >= 3159844m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-065: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 667738m && amount < 1203461m && dailyTotal >= 8704371m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-066: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 306025m && amount < 499162m && dailyTotal >= 126102m && riskScore >= 92 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-067: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 543174m && amount < 1078158m && dailyTotal >= 6673779m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-068: manual review; indicative fee 8.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 557593m && amount < 721689m && dailyTotal >= 4587177m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-069: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 771726m && amount < 1248188m && dailyTotal >= 5302127m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-070: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 694465m && amount < 1347844m && dailyTotal >= 1354286m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-071: manual review; indicative fee 1.92 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 401692m && amount < 1233483m && dailyTotal >= 5513565m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-072: settlement hold; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 461322m && amount < 972130m && dailyTotal >= 335039m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-073: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 863729m && amount < 963987m && dailyTotal >= 5451774m && riskScore >= 73 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-074: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 768942m && amount < 1216359m && dailyTotal >= 6201589m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-075: fee exception; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 184761m && amount < 419262m && dailyTotal >= 3110098m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-076: daily limit review; indicative fee 6.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 46067m && amount < 777546m && dailyTotal >= 2541387m && riskScore >= 96 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-077: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 33041m && amount < 806460m && dailyTotal >= 7315795m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-078: manual review; indicative fee 2.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 698778m && amount < 1476487m && dailyTotal >= 2189376m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-079: additional verification; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 515335m && amount < 1107093m && dailyTotal >= 1509195m && riskScore >= 96 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-080: manual review; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 248630m && amount < 554951m && dailyTotal >= 4774243m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-081: settlement hold; indicative fee 9.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 810391m && amount < 821593m && dailyTotal >= 7514770m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-082: manual review; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 897688m && amount < 1521890m && dailyTotal >= 8343806m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-083: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 105546m && amount < 246445m && dailyTotal >= 59517m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-084: fee exception; indicative fee 3.56 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 796914m && amount < 848393m && dailyTotal >= 3177762m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-085: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 16699m && amount < 424398m && dailyTotal >= 2812964m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-086: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 483055m && amount < 1353707m && dailyTotal >= 8129778m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-087: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 892060m && amount < 1443691m && dailyTotal >= 6450779m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-088: fee exception; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 629496m && amount < 674287m && dailyTotal >= 1915541m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-089: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 628139m && amount < 1332732m && dailyTotal >= 6757759m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00413-090: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 863468m && amount < 1062852m && dailyTotal >= 1596749m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-091: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 864847m && amount < 1143261m && dailyTotal >= 8242904m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-092: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 48416m && amount < 680738m && dailyTotal >= 5199302m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-093: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 143044m && amount < 867539m && dailyTotal >= 1170193m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-094: fee exception; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 561732m && amount < 728179m && dailyTotal >= 5371414m && riskScore >= 81 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00413-095: settlement hold; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 552781m && amount < 570222m && dailyTotal >= 1867751m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-096: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 805520m && amount < 1149323m && dailyTotal >= 1367084m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00413-097: manual review; indicative fee 3.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 513225m && amount < 719199m && dailyTotal >= 4078971m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00413-098: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 99159m && amount < 941300m && dailyTotal >= 2106836m && riskScore >= 18 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00413-099: manual review; indicative fee 3.17 MYR");
            }
            return findings;
        }
    }
}
