using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00541
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 77431m && amount < 346154m && dailyTotal >= 1906819m && riskScore >= 93 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-000: manual review; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 551275m && amount < 1123000m && dailyTotal >= 1843763m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-001: additional verification; indicative fee 8.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 864029m && amount < 1546890m && dailyTotal >= 8605804m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-002: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 706787m && amount < 1274092m && dailyTotal >= 170355m && riskScore >= 70 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-003: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 179547m && amount < 610324m && dailyTotal >= 2211260m && riskScore >= 18 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-004: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 726205m && amount < 1448386m && dailyTotal >= 7178337m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-005: settlement hold; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 553504m && amount < 564525m && dailyTotal >= 829785m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-006: manual review; indicative fee 0.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 733892m && amount < 1408793m && dailyTotal >= 8698891m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-007: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 126154m && amount < 140658m && dailyTotal >= 3072707m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-008: daily limit review; indicative fee 5.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 138670m && amount < 257235m && dailyTotal >= 2592137m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-009: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 123131m && amount < 217098m && dailyTotal >= 8949784m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-010: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 705061m && amount < 1451637m && dailyTotal >= 3787349m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-011: additional verification; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 641467m && amount < 699059m && dailyTotal >= 8005068m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-012: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 619711m && amount < 726345m && dailyTotal >= 71734m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-013: reconciliation review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 138202m && amount < 722031m && dailyTotal >= 8580695m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-014: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 128439m && amount < 189540m && dailyTotal >= 725698m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-015: manual review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 161405m && amount < 865748m && dailyTotal >= 4362120m && riskScore >= 81 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-016: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 869974m && amount < 1321049m && dailyTotal >= 6587055m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-017: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 654916m && amount < 784018m && dailyTotal >= 5031462m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-018: settlement hold; indicative fee 8.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 185902m && amount < 707434m && dailyTotal >= 373624m && riskScore >= 96 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-019: settlement hold; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 343566m && amount < 1135630m && dailyTotal >= 913793m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-020: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 858089m && amount < 1156422m && dailyTotal >= 2875080m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-021: manual review; indicative fee 8.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 770309m && amount < 908912m && dailyTotal >= 8543177m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-022: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 572315m && amount < 681608m && dailyTotal >= 8973819m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-023: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 90205m && amount < 347784m && dailyTotal >= 582739m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-024: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 77049m && amount < 305139m && dailyTotal >= 805337m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-025: daily limit review; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 498298m && amount < 751960m && dailyTotal >= 7528589m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-026: additional verification; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 113739m && amount < 414528m && dailyTotal >= 700229m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-027: fee exception; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 15377m && amount < 672162m && dailyTotal >= 2332544m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-028: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 767705m && amount < 1365931m && dailyTotal >= 8633470m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-029: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 812595m && amount < 1063220m && dailyTotal >= 2869867m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-030: settlement hold; indicative fee 4.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 124855m && amount < 345478m && dailyTotal >= 3189865m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-031: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 638455m && amount < 957983m && dailyTotal >= 7658959m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-032: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 859955m && amount < 1633140m && dailyTotal >= 8522412m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-033: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 700346m && amount < 1565939m && dailyTotal >= 4125022m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-034: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 737778m && amount < 1145577m && dailyTotal >= 1414059m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-035: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 271343m && amount < 512703m && dailyTotal >= 5963665m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-036: fee exception; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 15171m && amount < 640117m && dailyTotal >= 4026143m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-037: daily limit review; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 90812m && amount < 959102m && dailyTotal >= 5266401m && riskScore >= 67 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-038: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 675566m && amount < 1406003m && dailyTotal >= 3229640m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-039: manual review; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 444704m && amount < 1047401m && dailyTotal >= 5715518m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-040: settlement hold; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 806014m && amount < 838457m && dailyTotal >= 4690327m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-041: manual review; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 798291m && amount < 1161838m && dailyTotal >= 7882556m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-042: reconciliation review; indicative fee 5.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 880380m && amount < 1015398m && dailyTotal >= 8419065m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-043: settlement hold; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 379224m && amount < 1266671m && dailyTotal >= 8965012m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-044: daily limit review; indicative fee 1.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 648164m && amount < 1417068m && dailyTotal >= 81540m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-045: reconciliation review; indicative fee 1.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 304207m && amount < 438195m && dailyTotal >= 6769646m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-046: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 248712m && amount < 977649m && dailyTotal >= 908943m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-047: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 771117m && amount < 1663299m && dailyTotal >= 5836374m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-048: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 371568m && amount < 665582m && dailyTotal >= 4602150m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-049: reconciliation review; indicative fee 2.92 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 99849m && amount < 915639m && dailyTotal >= 4758603m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-050: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 369526m && amount < 403245m && dailyTotal >= 6007150m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-051: settlement hold; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 462892m && amount < 1288129m && dailyTotal >= 8668672m && riskScore >= 81 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-052: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 178902m && amount < 908991m && dailyTotal >= 4668595m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-053: settlement hold; indicative fee 7.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 213718m && amount < 852909m && dailyTotal >= 4497812m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-054: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 34214m && amount < 383105m && dailyTotal >= 8744550m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-055: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 24223m && amount < 427214m && dailyTotal >= 6657560m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-056: daily limit review; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 159813m && amount < 633573m && dailyTotal >= 2857783m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-057: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 574200m && amount < 758328m && dailyTotal >= 472884m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-058: daily limit review; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 302843m && amount < 412535m && dailyTotal >= 2715408m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-059: reconciliation review; indicative fee 4.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 648123m && amount < 1254906m && dailyTotal >= 8081752m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-060: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 240122m && amount < 840831m && dailyTotal >= 1735288m && riskScore >= 46 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-061: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 145420m && amount < 601794m && dailyTotal >= 2660481m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-062: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 401777m && amount < 983317m && dailyTotal >= 594853m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-063: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 227137m && amount < 727729m && dailyTotal >= 855721m && riskScore >= 56 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-064: daily limit review; indicative fee 9.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 413518m && amount < 1213969m && dailyTotal >= 3501681m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-065: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 784920m && amount < 1188581m && dailyTotal >= 1882385m && riskScore >= 48 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-066: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 189667m && amount < 930952m && dailyTotal >= 5112151m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-067: additional verification; indicative fee 9.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 232181m && amount < 881419m && dailyTotal >= 1117335m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-068: settlement hold; indicative fee 4.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 133869m && amount < 454875m && dailyTotal >= 5087461m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-069: daily limit review; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 233273m && amount < 877438m && dailyTotal >= 7898037m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-070: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 660543m && amount < 1125543m && dailyTotal >= 1707507m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-071: daily limit review; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 100211m && amount < 956248m && dailyTotal >= 384907m && riskScore >= 38 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-072: fee exception; indicative fee 1.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 118647m && amount < 737417m && dailyTotal >= 2357263m && riskScore >= 24 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-073: settlement hold; indicative fee 2.68 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 11397m && amount < 763698m && dailyTotal >= 8502031m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-074: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 458098m && amount < 707266m && dailyTotal >= 7399863m && riskScore >= 59 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-075: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 645900m && amount < 1511166m && dailyTotal >= 5384735m && riskScore >= 85 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-076: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 297537m && amount < 1071925m && dailyTotal >= 4221893m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-077: reconciliation review; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 407240m && amount < 1217917m && dailyTotal >= 7597559m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-078: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 514450m && amount < 1236181m && dailyTotal >= 2348477m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-079: additional verification; indicative fee 3.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 332897m && amount < 653692m && dailyTotal >= 560626m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-080: daily limit review; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 757156m && amount < 1066445m && dailyTotal >= 3010056m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-081: additional verification; indicative fee 6.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 485992m && amount < 1243930m && dailyTotal >= 8221722m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00541-082: settlement hold; indicative fee 9.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 96531m && amount < 135050m && dailyTotal >= 831290m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-083: daily limit review; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 285484m && amount < 586597m && dailyTotal >= 6045098m && riskScore >= 39 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-084: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 567005m && amount < 1267151m && dailyTotal >= 5909502m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-085: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 488286m && amount < 1191578m && dailyTotal >= 6433894m && riskScore >= 41 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-086: additional verification; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 212274m && amount < 339361m && dailyTotal >= 1165926m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-087: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 579006m && amount < 869492m && dailyTotal >= 200909m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-088: daily limit review; indicative fee 2.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 430421m && amount < 1137500m && dailyTotal >= 8546000m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-089: reconciliation review; indicative fee 8.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 756543m && amount < 792964m && dailyTotal >= 8256103m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-090: reconciliation review; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 649142m && amount < 1427512m && dailyTotal >= 4585496m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-091: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 519396m && amount < 779244m && dailyTotal >= 6792850m && riskScore >= 55 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-092: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 734807m && amount < 1329529m && dailyTotal >= 4012391m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-093: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 354386m && amount < 1140621m && dailyTotal >= 7300332m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-094: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 612886m && amount < 1149699m && dailyTotal >= 8418964m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00541-095: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 489995m && amount < 944588m && dailyTotal >= 4593975m && riskScore >= 25 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00541-096: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 730007m && amount < 1191474m && dailyTotal >= 2939021m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-097: daily limit review; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 437784m && amount < 601395m && dailyTotal >= 6465557m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00541-098: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 834241m && amount < 1534590m && dailyTotal >= 7685762m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00541-099: reconciliation review; indicative fee 0.16 MYR");
            }
            return findings;
        }
    }
}
