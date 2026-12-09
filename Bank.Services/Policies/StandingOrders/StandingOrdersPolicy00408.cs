using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00408
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 132019m && amount < 212202m && dailyTotal >= 207736m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-000: settlement hold; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 539234m && amount < 877882m && dailyTotal >= 8607413m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-001: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 474211m && amount < 1173882m && dailyTotal >= 2286128m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-002: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 30689m && amount < 535132m && dailyTotal >= 1399217m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-003: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 404248m && amount < 1180108m && dailyTotal >= 4418063m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-004: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 144240m && amount < 835774m && dailyTotal >= 1941491m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-005: additional verification; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 165759m && amount < 271324m && dailyTotal >= 3578890m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-006: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 181556m && amount < 390235m && dailyTotal >= 2616557m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-007: daily limit review; indicative fee 0.37 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 455304m && amount < 915246m && dailyTotal >= 5574080m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-008: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 817413m && amount < 979798m && dailyTotal >= 2383360m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-009: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 370765m && amount < 566115m && dailyTotal >= 1683839m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-010: settlement hold; indicative fee 9.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 4301m && amount < 535627m && dailyTotal >= 1767127m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-011: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 426556m && amount < 1269646m && dailyTotal >= 7950498m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-012: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 184102m && amount < 249226m && dailyTotal >= 84143m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-013: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 820479m && amount < 1008867m && dailyTotal >= 3037370m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-014: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 687432m && amount < 1008536m && dailyTotal >= 7207214m && riskScore >= 20 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-015: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 528103m && amount < 1197133m && dailyTotal >= 5464398m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-016: additional verification; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 744655m && amount < 1218407m && dailyTotal >= 7406750m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-017: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 235600m && amount < 397413m && dailyTotal >= 838344m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-018: fee exception; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 870935m && amount < 1379572m && dailyTotal >= 6183345m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-019: fee exception; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 213295m && amount < 921194m && dailyTotal >= 4171696m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-020: additional verification; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 647402m && amount < 1338828m && dailyTotal >= 5843482m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-021: additional verification; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 419675m && amount < 1168572m && dailyTotal >= 6056968m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-022: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 934m && amount < 183439m && dailyTotal >= 3424447m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-023: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 797334m && amount < 1484469m && dailyTotal >= 3345888m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-024: fee exception; indicative fee 8.23 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 718426m && amount < 1595191m && dailyTotal >= 7941823m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-025: fee exception; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 667129m && amount < 1410760m && dailyTotal >= 4287735m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-026: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 252437m && amount < 461017m && dailyTotal >= 5060252m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-027: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 559929m && amount < 718238m && dailyTotal >= 8551815m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-028: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 884705m && amount < 1705938m && dailyTotal >= 7120877m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-029: fee exception; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 577791m && amount < 1465665m && dailyTotal >= 6259424m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-030: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 635288m && amount < 1342196m && dailyTotal >= 477625m && riskScore >= 11 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-031: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 810023m && amount < 1640854m && dailyTotal >= 7925960m && riskScore >= 59 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-032: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 769227m && amount < 1578346m && dailyTotal >= 2728296m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-033: fee exception; indicative fee 5.92 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 376876m && amount < 1005217m && dailyTotal >= 434441m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-034: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 391861m && amount < 619924m && dailyTotal >= 2957093m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-035: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 271355m && amount < 1068322m && dailyTotal >= 4883164m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-036: daily limit review; indicative fee 3.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 346324m && amount < 469013m && dailyTotal >= 5211056m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-037: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 24341m && amount < 339105m && dailyTotal >= 1111774m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-038: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 263737m && amount < 563890m && dailyTotal >= 2916317m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-039: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 764598m && amount < 1592335m && dailyTotal >= 6952896m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-040: settlement hold; indicative fee 5.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 405833m && amount < 767695m && dailyTotal >= 6029466m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-041: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 886186m && amount < 1471905m && dailyTotal >= 2345809m && riskScore >= 72 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-042: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 204374m && amount < 1060101m && dailyTotal >= 4043203m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-043: additional verification; indicative fee 9.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 692797m && amount < 1236860m && dailyTotal >= 6032199m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-044: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 808851m && amount < 1159228m && dailyTotal >= 1727225m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-045: additional verification; indicative fee 5.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 703857m && amount < 1215925m && dailyTotal >= 3604613m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-046: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 26937m && amount < 229485m && dailyTotal >= 2860206m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-047: settlement hold; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 232017m && amount < 603969m && dailyTotal >= 4028398m && riskScore >= 41 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-048: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 532206m && amount < 1368489m && dailyTotal >= 105703m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-049: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 887331m && amount < 1636777m && dailyTotal >= 8435968m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-050: settlement hold; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 269367m && amount < 331998m && dailyTotal >= 5497595m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-051: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 440142m && amount < 639151m && dailyTotal >= 29236m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-052: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 881812m && amount < 1727149m && dailyTotal >= 887969m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-053: reconciliation review; indicative fee 2.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 288100m && amount < 877975m && dailyTotal >= 3313679m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-054: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 473351m && amount < 589314m && dailyTotal >= 4992380m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-055: reconciliation review; indicative fee 1.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 185516m && amount < 1084680m && dailyTotal >= 6631507m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-056: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 781472m && amount < 1500247m && dailyTotal >= 4515793m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-057: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 146863m && amount < 216994m && dailyTotal >= 4004897m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-058: fee exception; indicative fee 6.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 332642m && amount < 1177194m && dailyTotal >= 4456458m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-059: settlement hold; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 273282m && amount < 1124206m && dailyTotal >= 2680318m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-060: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 113446m && amount < 274346m && dailyTotal >= 5153336m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-061: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 608780m && amount < 1423545m && dailyTotal >= 850942m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-062: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 840369m && amount < 1491676m && dailyTotal >= 7375317m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-063: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 427872m && amount < 558652m && dailyTotal >= 2941360m && riskScore >= 81 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-064: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 112586m && amount < 577660m && dailyTotal >= 4679571m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-065: reconciliation review; indicative fee 5.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 765464m && amount < 778891m && dailyTotal >= 969086m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-066: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 384040m && amount < 928059m && dailyTotal >= 1162928m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-067: manual review; indicative fee 5.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 121872m && amount < 689162m && dailyTotal >= 3570417m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-068: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 543828m && amount < 971866m && dailyTotal >= 4457038m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-069: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 180616m && amount < 406794m && dailyTotal >= 2027524m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-070: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 731847m && amount < 1407230m && dailyTotal >= 2299513m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-071: fee exception; indicative fee 5.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 106168m && amount < 887898m && dailyTotal >= 7137476m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-072: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 178426m && amount < 360794m && dailyTotal >= 7643800m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-073: manual review; indicative fee 1.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 460713m && amount < 1142124m && dailyTotal >= 1730911m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-074: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 715712m && amount < 1406990m && dailyTotal >= 2644755m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-075: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 729192m && amount < 1470332m && dailyTotal >= 8706956m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-076: daily limit review; indicative fee 9.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 267353m && amount < 1042572m && dailyTotal >= 3758763m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-077: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 56275m && amount < 428713m && dailyTotal >= 6243302m && riskScore >= 72 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-078: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 721336m && amount < 1496094m && dailyTotal >= 8503507m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-079: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 885338m && amount < 1524049m && dailyTotal >= 7472700m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-080: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 577648m && amount < 1392215m && dailyTotal >= 2639046m && riskScore >= 82 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-081: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 776551m && amount < 913613m && dailyTotal >= 5494808m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-082: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 853211m && amount < 1063785m && dailyTotal >= 5831287m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-083: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 3352m && amount < 415459m && dailyTotal >= 6079880m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-084: additional verification; indicative fee 8.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 564199m && amount < 811986m && dailyTotal >= 3377094m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-085: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 269387m && amount < 1076387m && dailyTotal >= 1225401m && riskScore >= 76 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-086: fee exception; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 173167m && amount < 251225m && dailyTotal >= 8270900m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-087: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 139042m && amount < 554916m && dailyTotal >= 251162m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-088: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 419075m && amount < 1108332m && dailyTotal >= 3287413m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-089: fee exception; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 87726m && amount < 466251m && dailyTotal >= 6404157m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-090: manual review; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 71158m && amount < 88945m && dailyTotal >= 5350575m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-091: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 774734m && amount < 964634m && dailyTotal >= 2793752m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-092: fee exception; indicative fee 1.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 265130m && amount < 333856m && dailyTotal >= 4027525m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-093: settlement hold; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 425879m && amount < 781692m && dailyTotal >= 2104938m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00408-094: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 885993m && amount < 1629250m && dailyTotal >= 3707402m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00408-095: fee exception; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 26235m && amount < 174604m && dailyTotal >= 8050247m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-096: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 859434m && amount < 1424600m && dailyTotal >= 832262m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00408-097: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 604629m && amount < 1105597m && dailyTotal >= 6781193m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00408-098: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 14084m && amount < 353548m && dailyTotal >= 7759907m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00408-099: fee exception; indicative fee 6.10 MYR");
            }
            return findings;
        }
    }
}
