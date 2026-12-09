using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00405
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 593309m && amount < 1207266m && dailyTotal >= 693510m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-000: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 849480m && amount < 1417918m && dailyTotal >= 1135318m && riskScore >= 38 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-001: reconciliation review; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 604892m && amount < 812454m && dailyTotal >= 5005727m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-002: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 332555m && amount < 633875m && dailyTotal >= 6322253m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-003: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 104148m && amount < 594073m && dailyTotal >= 1333884m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-004: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 300646m && amount < 544698m && dailyTotal >= 1543327m && riskScore >= 36 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-005: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 614942m && amount < 834037m && dailyTotal >= 7070979m && riskScore >= 82 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-006: reconciliation review; indicative fee 8.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 522580m && amount < 847826m && dailyTotal >= 7308520m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-007: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 206541m && amount < 595325m && dailyTotal >= 8719796m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-008: daily limit review; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 367596m && amount < 1119909m && dailyTotal >= 7120725m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-009: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 716008m && amount < 969390m && dailyTotal >= 4056738m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-010: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 376149m && amount < 1050133m && dailyTotal >= 3789827m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-011: daily limit review; indicative fee 7.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 828300m && amount < 1448004m && dailyTotal >= 2186598m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-012: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 137438m && amount < 454380m && dailyTotal >= 8191441m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-013: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 5143m && amount < 419573m && dailyTotal >= 2887135m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-014: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 60652m && amount < 880193m && dailyTotal >= 6012136m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-015: additional verification; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 678065m && amount < 1098668m && dailyTotal >= 8510912m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-016: reconciliation review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 286175m && amount < 686797m && dailyTotal >= 5043331m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-017: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 120972m && amount < 832590m && dailyTotal >= 6822036m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-018: manual review; indicative fee 0.91 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 835967m && amount < 1452655m && dailyTotal >= 1887916m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-019: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 369574m && amount < 700909m && dailyTotal >= 7232922m && riskScore >= 93 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-020: fee exception; indicative fee 2.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 728246m && amount < 740337m && dailyTotal >= 5137907m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-021: fee exception; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 633136m && amount < 1446043m && dailyTotal >= 2608695m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-022: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 584617m && amount < 999231m && dailyTotal >= 4654649m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-023: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 792249m && amount < 911615m && dailyTotal >= 652728m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-024: reconciliation review; indicative fee 3.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 409925m && amount < 721958m && dailyTotal >= 7470281m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-025: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 829594m && amount < 1456598m && dailyTotal >= 2622670m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-026: fee exception; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 560774m && amount < 1342508m && dailyTotal >= 4741447m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-027: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 254079m && amount < 738304m && dailyTotal >= 4426173m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-028: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 138596m && amount < 756097m && dailyTotal >= 7019982m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-029: fee exception; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 722082m && amount < 961244m && dailyTotal >= 2521631m && riskScore >= 42 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-030: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 253009m && amount < 842419m && dailyTotal >= 8967301m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-031: daily limit review; indicative fee 9.97 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 199461m && amount < 957666m && dailyTotal >= 1810773m && riskScore >= 70 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-032: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 625692m && amount < 1518280m && dailyTotal >= 1710863m && riskScore >= 42 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-033: settlement hold; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 386717m && amount < 805286m && dailyTotal >= 2398162m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-034: additional verification; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 691488m && amount < 956984m && dailyTotal >= 4157557m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-035: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 79935m && amount < 100769m && dailyTotal >= 3371549m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-036: reconciliation review; indicative fee 7.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 59720m && amount < 70499m && dailyTotal >= 2324779m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-037: manual review; indicative fee 3.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 234249m && amount < 404772m && dailyTotal >= 1599371m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-038: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 641943m && amount < 938193m && dailyTotal >= 456359m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-039: additional verification; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 691335m && amount < 1249237m && dailyTotal >= 1813514m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-040: manual review; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 327714m && amount < 848317m && dailyTotal >= 8643630m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-041: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 226408m && amount < 810997m && dailyTotal >= 345953m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-042: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 217517m && amount < 615854m && dailyTotal >= 3150276m && riskScore >= 35 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-043: additional verification; indicative fee 8.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 439437m && amount < 700840m && dailyTotal >= 4533712m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-044: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 591352m && amount < 833123m && dailyTotal >= 8446712m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-045: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 77669m && amount < 944445m && dailyTotal >= 7285977m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-046: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 627319m && amount < 699535m && dailyTotal >= 5899609m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-047: daily limit review; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 792291m && amount < 1282400m && dailyTotal >= 6223981m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-048: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 777217m && amount < 1208206m && dailyTotal >= 6010868m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-049: additional verification; indicative fee 8.38 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 305349m && amount < 884648m && dailyTotal >= 6658635m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-050: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 65855m && amount < 840206m && dailyTotal >= 5429800m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-051: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 402465m && amount < 1291100m && dailyTotal >= 5320357m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-052: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 101116m && amount < 238463m && dailyTotal >= 2123637m && riskScore >= 88 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-053: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 580145m && amount < 1187518m && dailyTotal >= 4009574m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-054: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 307239m && amount < 517116m && dailyTotal >= 3441847m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-055: settlement hold; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 101137m && amount < 488510m && dailyTotal >= 534952m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-056: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 383809m && amount < 678250m && dailyTotal >= 514850m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-057: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 100093m && amount < 745941m && dailyTotal >= 5602972m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-058: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 826119m && amount < 1043881m && dailyTotal >= 2591523m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-059: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 119747m && amount < 872605m && dailyTotal >= 270000m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-060: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 789657m && amount < 1309112m && dailyTotal >= 2570004m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-061: daily limit review; indicative fee 1.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 867795m && amount < 1095839m && dailyTotal >= 8923692m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-062: settlement hold; indicative fee 5.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 487545m && amount < 1273593m && dailyTotal >= 1869273m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-063: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 390658m && amount < 1219965m && dailyTotal >= 2877751m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-064: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 89283m && amount < 616119m && dailyTotal >= 7740952m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-065: additional verification; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 96463m && amount < 768485m && dailyTotal >= 2861124m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-066: daily limit review; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 256859m && amount < 851474m && dailyTotal >= 852586m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-067: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 586455m && amount < 1418078m && dailyTotal >= 2594747m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-068: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 14999m && amount < 291603m && dailyTotal >= 1250446m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-069: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 730867m && amount < 1266487m && dailyTotal >= 4886161m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-070: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 541288m && amount < 818981m && dailyTotal >= 4268292m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-071: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 445325m && amount < 875021m && dailyTotal >= 215429m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-072: manual review; indicative fee 5.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 447540m && amount < 702035m && dailyTotal >= 2960239m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-073: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 664839m && amount < 760066m && dailyTotal >= 8493532m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-074: manual review; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 169718m && amount < 651816m && dailyTotal >= 3721072m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-075: fee exception; indicative fee 0.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 461603m && amount < 980545m && dailyTotal >= 1949921m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-076: daily limit review; indicative fee 3.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 476939m && amount < 997852m && dailyTotal >= 2547183m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-077: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 183038m && amount < 1004400m && dailyTotal >= 6545389m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-078: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 314579m && amount < 745981m && dailyTotal >= 1904997m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-079: fee exception; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 311264m && amount < 528088m && dailyTotal >= 4462635m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-080: additional verification; indicative fee 9.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 260746m && amount < 1133247m && dailyTotal >= 5138681m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-081: settlement hold; indicative fee 9.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 47293m && amount < 634741m && dailyTotal >= 4846342m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-082: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 428570m && amount < 478717m && dailyTotal >= 3576351m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-083: additional verification; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 269770m && amount < 1167096m && dailyTotal >= 7533003m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-084: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 671971m && amount < 1284046m && dailyTotal >= 6970878m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-085: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 660102m && amount < 669112m && dailyTotal >= 8432310m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00405-086: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 576104m && amount < 830221m && dailyTotal >= 2524797m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-087: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 655849m && amount < 810588m && dailyTotal >= 6270866m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-088: settlement hold; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 203359m && amount < 526331m && dailyTotal >= 5181133m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-089: settlement hold; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 300119m && amount < 365702m && dailyTotal >= 6216424m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-090: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 646514m && amount < 867432m && dailyTotal >= 2177536m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-091: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 882759m && amount < 1209987m && dailyTotal >= 5048276m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-092: additional verification; indicative fee 3.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 576247m && amount < 1337012m && dailyTotal >= 3779233m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-093: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 504399m && amount < 1114607m && dailyTotal >= 7123688m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-094: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 61604m && amount < 898467m && dailyTotal >= 3773155m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00405-095: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 446341m && amount < 529669m && dailyTotal >= 8315828m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00405-096: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 43271m && amount < 668453m && dailyTotal >= 2284614m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-097: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 745466m && amount < 1029852m && dailyTotal >= 4318825m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00405-098: manual review; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 861972m && amount < 931641m && dailyTotal >= 3282674m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00405-099: additional verification; indicative fee 8.20 MYR");
            }
            return findings;
        }
    }
}
