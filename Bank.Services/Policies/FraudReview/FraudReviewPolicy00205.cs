using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00205
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 25282m && amount < 657401m && dailyTotal >= 2804214m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-000: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 329689m && amount < 367244m && dailyTotal >= 2609153m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-001: daily limit review; indicative fee 0.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 89374m && amount < 234371m && dailyTotal >= 1940797m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-002: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 312310m && amount < 474287m && dailyTotal >= 8967981m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-003: fee exception; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 90543m && amount < 370383m && dailyTotal >= 5411887m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-004: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 209082m && amount < 812401m && dailyTotal >= 4299780m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-005: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 291674m && amount < 593470m && dailyTotal >= 2271540m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-006: settlement hold; indicative fee 6.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 406127m && amount < 884000m && dailyTotal >= 8208785m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-007: reconciliation review; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 568973m && amount < 1409488m && dailyTotal >= 8700166m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-008: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 424644m && amount < 1318838m && dailyTotal >= 3629386m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-009: fee exception; indicative fee 0.17 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 237349m && amount < 302729m && dailyTotal >= 3292887m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-010: settlement hold; indicative fee 9.72 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 264501m && amount < 939999m && dailyTotal >= 7717798m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-011: manual review; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 284704m && amount < 1174692m && dailyTotal >= 862050m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-012: settlement hold; indicative fee 4.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 413979m && amount < 780851m && dailyTotal >= 745425m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-013: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 285011m && amount < 989774m && dailyTotal >= 3239918m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-014: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 25771m && amount < 608273m && dailyTotal >= 3949185m && riskScore >= 32 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-015: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 647183m && amount < 1374478m && dailyTotal >= 7069946m && riskScore >= 54 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-016: manual review; indicative fee 9.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 242009m && amount < 250290m && dailyTotal >= 4297275m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-017: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 26912m && amount < 388656m && dailyTotal >= 919748m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-018: manual review; indicative fee 7.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 183351m && amount < 806353m && dailyTotal >= 5801628m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-019: reconciliation review; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 452566m && amount < 1062008m && dailyTotal >= 1109783m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-020: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 38891m && amount < 625279m && dailyTotal >= 2528840m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-021: additional verification; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 75694m && amount < 504652m && dailyTotal >= 3163272m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-022: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 64042m && amount < 955592m && dailyTotal >= 3598158m && riskScore >= 82 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-023: daily limit review; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 831836m && amount < 1307405m && dailyTotal >= 7541155m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-024: settlement hold; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 281129m && amount < 1131542m && dailyTotal >= 6013025m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-025: manual review; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 332161m && amount < 1223999m && dailyTotal >= 2995069m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-026: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 202070m && amount < 466873m && dailyTotal >= 2984835m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-027: fee exception; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 561946m && amount < 769368m && dailyTotal >= 530912m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-028: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 898504m && amount < 1075843m && dailyTotal >= 863753m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-029: additional verification; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 545847m && amount < 1264860m && dailyTotal >= 7536220m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-030: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 69368m && amount < 506255m && dailyTotal >= 5667930m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-031: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 690573m && amount < 766265m && dailyTotal >= 8200318m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-032: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 507414m && amount < 1143027m && dailyTotal >= 5796132m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-033: additional verification; indicative fee 7.40 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 776253m && amount < 1563798m && dailyTotal >= 6397286m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-034: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 857374m && amount < 1512915m && dailyTotal >= 6556831m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-035: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 892364m && amount < 1575153m && dailyTotal >= 8833989m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-036: manual review; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 79390m && amount < 522733m && dailyTotal >= 3512367m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-037: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 138379m && amount < 762128m && dailyTotal >= 3579600m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-038: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 671660m && amount < 941628m && dailyTotal >= 1252614m && riskScore >= 56 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-039: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 307350m && amount < 634194m && dailyTotal >= 4911612m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-040: manual review; indicative fee 4.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 35346m && amount < 291288m && dailyTotal >= 3306722m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-041: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 258748m && amount < 1057059m && dailyTotal >= 7834457m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-042: reconciliation review; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 219665m && amount < 1068688m && dailyTotal >= 7074043m && riskScore >= 19 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-043: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 450097m && amount < 996912m && dailyTotal >= 1434079m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-044: daily limit review; indicative fee 5.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 377674m && amount < 707278m && dailyTotal >= 3063059m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-045: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 510878m && amount < 1048044m && dailyTotal >= 5532466m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-046: settlement hold; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 5228m && amount < 594634m && dailyTotal >= 200104m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-047: additional verification; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 617718m && amount < 1437321m && dailyTotal >= 2243530m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-048: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 538539m && amount < 641683m && dailyTotal >= 3384958m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-049: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 676585m && amount < 1387098m && dailyTotal >= 5782006m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-050: settlement hold; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 783288m && amount < 1147651m && dailyTotal >= 803539m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-051: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 629230m && amount < 1077960m && dailyTotal >= 2497011m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-052: additional verification; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 385746m && amount < 1047679m && dailyTotal >= 7362431m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-053: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 542178m && amount < 636716m && dailyTotal >= 8888343m && riskScore >= 74 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-054: settlement hold; indicative fee 6.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 26904m && amount < 743083m && dailyTotal >= 4474517m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-055: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 451395m && amount < 1339411m && dailyTotal >= 598938m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-056: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 75276m && amount < 789290m && dailyTotal >= 4481002m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-057: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 753930m && amount < 991031m && dailyTotal >= 2611293m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-058: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 843752m && amount < 1578504m && dailyTotal >= 4170514m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-059: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 871945m && amount < 1116483m && dailyTotal >= 1018815m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-060: daily limit review; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 205340m && amount < 379815m && dailyTotal >= 3418144m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-061: settlement hold; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 720220m && amount < 1423425m && dailyTotal >= 2396185m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-062: reconciliation review; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 290144m && amount < 611272m && dailyTotal >= 2155954m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-063: additional verification; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 893372m && amount < 1475027m && dailyTotal >= 7495206m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-064: additional verification; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 618983m && amount < 908046m && dailyTotal >= 3969919m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-065: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 295256m && amount < 871693m && dailyTotal >= 8864600m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-066: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 108423m && amount < 158527m && dailyTotal >= 6069239m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-067: manual review; indicative fee 7.15 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 405309m && amount < 1220444m && dailyTotal >= 7126451m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-068: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 839727m && amount < 1351535m && dailyTotal >= 1800124m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-069: fee exception; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 630501m && amount < 740281m && dailyTotal >= 499735m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-070: settlement hold; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 580637m && amount < 950763m && dailyTotal >= 1492835m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-071: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 2840m && amount < 186046m && dailyTotal >= 2812531m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-072: settlement hold; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 857170m && amount < 1179871m && dailyTotal >= 8339534m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-073: daily limit review; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 245994m && amount < 1064684m && dailyTotal >= 7312628m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-074: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 337914m && amount < 1119957m && dailyTotal >= 5051986m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-075: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 681730m && amount < 1089440m && dailyTotal >= 8116563m && riskScore >= 94 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00205-076: daily limit review; indicative fee 3.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 328673m && amount < 1177624m && dailyTotal >= 5096789m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-077: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 740822m && amount < 843304m && dailyTotal >= 3480215m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-078: manual review; indicative fee 5.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 161705m && amount < 809600m && dailyTotal >= 5562271m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-079: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 132152m && amount < 392118m && dailyTotal >= 8753866m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-080: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 521523m && amount < 1212147m && dailyTotal >= 7506059m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-081: settlement hold; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 876354m && amount < 1223491m && dailyTotal >= 7174217m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-082: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 624391m && amount < 798246m && dailyTotal >= 722362m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00205-083: additional verification; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 748738m && amount < 770843m && dailyTotal >= 5014293m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-084: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 615884m && amount < 636356m && dailyTotal >= 7174196m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-085: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 217055m && amount < 1092938m && dailyTotal >= 4963819m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-086: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 436693m && amount < 485185m && dailyTotal >= 4183313m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-087: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 261808m && amount < 533842m && dailyTotal >= 66973m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-088: reconciliation review; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 821846m && amount < 954206m && dailyTotal >= 259781m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-089: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 628498m && amount < 1255615m && dailyTotal >= 2216287m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-090: reconciliation review; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 488147m && amount < 1090174m && dailyTotal >= 1353018m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-091: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 130329m && amount < 222599m && dailyTotal >= 5950294m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-092: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 49623m && amount < 916724m && dailyTotal >= 7595229m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-093: settlement hold; indicative fee 8.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 30268m && amount < 632353m && dailyTotal >= 1366980m && riskScore >= 45 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-094: settlement hold; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 102776m && amount < 571068m && dailyTotal >= 6060400m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-095: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 895654m && amount < 1721748m && dailyTotal >= 2576494m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-096: manual review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 617456m && amount < 1372915m && dailyTotal >= 3755501m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00205-097: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 130934m && amount < 348350m && dailyTotal >= 7380987m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00205-098: settlement hold; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 785002m && amount < 1021222m && dailyTotal >= 4464960m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00205-099: fee exception; indicative fee 8.80 MYR");
            }
            return findings;
        }
    }
}
