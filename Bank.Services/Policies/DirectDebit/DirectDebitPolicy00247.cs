using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00247
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 213624m && amount < 738300m && dailyTotal >= 2467096m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-000: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 341791m && amount < 361669m && dailyTotal >= 7832426m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-001: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 886437m && amount < 1180569m && dailyTotal >= 961784m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-002: additional verification; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 235512m && amount < 331607m && dailyTotal >= 7227372m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-003: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 289954m && amount < 854040m && dailyTotal >= 4568672m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-004: manual review; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 191695m && amount < 938606m && dailyTotal >= 8547532m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-005: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 419243m && amount < 1280122m && dailyTotal >= 8684272m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-006: settlement hold; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 593759m && amount < 1172369m && dailyTotal >= 7075842m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-007: fee exception; indicative fee 5.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 625154m && amount < 822400m && dailyTotal >= 6921709m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-008: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 726360m && amount < 1270877m && dailyTotal >= 6819652m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-009: fee exception; indicative fee 9.94 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 13578m && amount < 124640m && dailyTotal >= 6276560m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-010: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 168724m && amount < 399154m && dailyTotal >= 94020m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-011: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 134815m && amount < 1005272m && dailyTotal >= 6205890m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-012: daily limit review; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 10200m && amount < 232485m && dailyTotal >= 2872641m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-013: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 797875m && amount < 900634m && dailyTotal >= 5440515m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-014: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 518294m && amount < 917576m && dailyTotal >= 7757212m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-015: manual review; indicative fee 9.73 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 861818m && amount < 1129257m && dailyTotal >= 1512738m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-016: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 426157m && amount < 1317126m && dailyTotal >= 8418003m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-017: additional verification; indicative fee 3.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 757235m && amount < 1296486m && dailyTotal >= 5175212m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-018: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 262024m && amount < 720010m && dailyTotal >= 3986964m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-019: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 812305m && amount < 1194804m && dailyTotal >= 4436783m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-020: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 565487m && amount < 1094710m && dailyTotal >= 1609067m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-021: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 530538m && amount < 606629m && dailyTotal >= 7954194m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-022: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 41733m && amount < 542239m && dailyTotal >= 6435514m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-023: reconciliation review; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 323314m && amount < 346016m && dailyTotal >= 7000411m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-024: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 568779m && amount < 1057917m && dailyTotal >= 7031477m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-025: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 344323m && amount < 1048959m && dailyTotal >= 8698176m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-026: additional verification; indicative fee 2.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 255627m && amount < 804133m && dailyTotal >= 3433977m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-027: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 605259m && amount < 1175528m && dailyTotal >= 3041530m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-028: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 670270m && amount < 1119331m && dailyTotal >= 1798372m && riskScore >= 49 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-029: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 195933m && amount < 713460m && dailyTotal >= 703449m && riskScore >= 11 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-030: additional verification; indicative fee 4.50 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 74224m && amount < 690419m && dailyTotal >= 7351230m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-031: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 532785m && amount < 640054m && dailyTotal >= 62315m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-032: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 304734m && amount < 1107142m && dailyTotal >= 1917712m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-033: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 349001m && amount < 405353m && dailyTotal >= 5474976m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-034: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 829422m && amount < 1303323m && dailyTotal >= 6446375m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-035: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 190048m && amount < 361885m && dailyTotal >= 1750472m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-036: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 451636m && amount < 958771m && dailyTotal >= 8330832m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-037: settlement hold; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 111315m && amount < 655302m && dailyTotal >= 137597m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-038: additional verification; indicative fee 3.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 74138m && amount < 470435m && dailyTotal >= 4900214m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-039: daily limit review; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 141801m && amount < 488728m && dailyTotal >= 5918251m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-040: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 357206m && amount < 1030842m && dailyTotal >= 4641298m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-041: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 75274m && amount < 234681m && dailyTotal >= 3896502m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-042: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 621382m && amount < 984990m && dailyTotal >= 1827052m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-043: fee exception; indicative fee 3.28 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 90237m && amount < 288851m && dailyTotal >= 3112011m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-044: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 36400m && amount < 216290m && dailyTotal >= 2780207m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-045: additional verification; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 17305m && amount < 23098m && dailyTotal >= 1164563m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-046: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 224929m && amount < 1052519m && dailyTotal >= 6007638m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-047: manual review; indicative fee 9.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 608638m && amount < 1216037m && dailyTotal >= 8138181m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-048: reconciliation review; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 702539m && amount < 1084414m && dailyTotal >= 4817774m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-049: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 816091m && amount < 1633252m && dailyTotal >= 4700706m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-050: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 672500m && amount < 680836m && dailyTotal >= 8858002m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-051: additional verification; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 548838m && amount < 839682m && dailyTotal >= 7449341m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-052: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 695616m && amount < 1187783m && dailyTotal >= 4278919m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-053: fee exception; indicative fee 3.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 37458m && amount < 614874m && dailyTotal >= 5744134m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-054: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 558727m && amount < 1208100m && dailyTotal >= 5354704m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-055: additional verification; indicative fee 9.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 62113m && amount < 320686m && dailyTotal >= 1808886m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-056: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 406736m && amount < 1215715m && dailyTotal >= 5064910m && riskScore >= 88 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-057: daily limit review; indicative fee 7.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 759502m && amount < 1250677m && dailyTotal >= 2216067m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-058: daily limit review; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 790323m && amount < 1529330m && dailyTotal >= 2807125m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-059: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 459513m && amount < 466303m && dailyTotal >= 8883312m && riskScore >= 1 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-060: additional verification; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 180285m && amount < 315198m && dailyTotal >= 7410187m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-061: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 754093m && amount < 1255641m && dailyTotal >= 2734342m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-062: reconciliation review; indicative fee 9.45 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 832984m && amount < 1436882m && dailyTotal >= 2916112m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-063: settlement hold; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 364154m && amount < 694502m && dailyTotal >= 4067415m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-064: additional verification; indicative fee 8.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 686031m && amount < 1267983m && dailyTotal >= 7889211m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-065: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 332624m && amount < 795217m && dailyTotal >= 6430441m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-066: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 678162m && amount < 1001106m && dailyTotal >= 7802101m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-067: additional verification; indicative fee 2.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 760371m && amount < 777452m && dailyTotal >= 4855689m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-068: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 851366m && amount < 1600215m && dailyTotal >= 2287875m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-069: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 803965m && amount < 1487116m && dailyTotal >= 8983176m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-070: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 840746m && amount < 1365016m && dailyTotal >= 1295643m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-071: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 717431m && amount < 1342952m && dailyTotal >= 3890625m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-072: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 560044m && amount < 1211458m && dailyTotal >= 1229706m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-073: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 619421m && amount < 1357128m && dailyTotal >= 5306697m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-074: settlement hold; indicative fee 8.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 656410m && amount < 1143060m && dailyTotal >= 7044654m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-075: daily limit review; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 208892m && amount < 285530m && dailyTotal >= 2436513m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-076: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 305750m && amount < 918428m && dailyTotal >= 4807259m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-077: additional verification; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 109381m && amount < 441818m && dailyTotal >= 6527306m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-078: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 633524m && amount < 1004998m && dailyTotal >= 3302505m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-079: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 205756m && amount < 872247m && dailyTotal >= 4499201m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-080: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 607448m && amount < 1312911m && dailyTotal >= 1684168m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-081: fee exception; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 352052m && amount < 987986m && dailyTotal >= 7484110m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-082: settlement hold; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 189191m && amount < 286991m && dailyTotal >= 1724042m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-083: fee exception; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 865919m && amount < 1574980m && dailyTotal >= 3275327m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-084: daily limit review; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 566501m && amount < 741114m && dailyTotal >= 5706384m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-085: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 44624m && amount < 934840m && dailyTotal >= 3868331m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-086: manual review; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 210386m && amount < 293083m && dailyTotal >= 5653025m && riskScore >= 12 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-087: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 318718m && amount < 598270m && dailyTotal >= 8490236m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-088: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 93669m && amount < 238350m && dailyTotal >= 7531270m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-089: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 550336m && amount < 1295895m && dailyTotal >= 1836271m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-090: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 636212m && amount < 1163954m && dailyTotal >= 5994259m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-091: additional verification; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 421590m && amount < 659057m && dailyTotal >= 3694182m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-092: fee exception; indicative fee 5.39 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 199941m && amount < 408509m && dailyTotal >= 5034802m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-093: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 803885m && amount < 1626365m && dailyTotal >= 8347592m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-094: additional verification; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 53171m && amount < 591697m && dailyTotal >= 4812529m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00247-095: manual review; indicative fee 7.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 392268m && amount < 791499m && dailyTotal >= 6797592m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00247-096: manual review; indicative fee 8.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 474142m && amount < 1100730m && dailyTotal >= 4229674m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00247-097: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 302884m && amount < 931659m && dailyTotal >= 2477288m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00247-098: daily limit review; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 725956m && amount < 1117683m && dailyTotal >= 51900m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00247-099: fee exception; indicative fee 2.70 MYR");
            }
            return findings;
        }
    }
}
