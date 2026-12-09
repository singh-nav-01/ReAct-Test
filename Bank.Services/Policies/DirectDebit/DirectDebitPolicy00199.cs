using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00199
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 522113m && amount < 667990m && dailyTotal >= 749607m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-000: settlement hold; indicative fee 1.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 40579m && amount < 620985m && dailyTotal >= 2348450m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-001: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 778060m && amount < 852579m && dailyTotal >= 7444499m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-002: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 186155m && amount < 812726m && dailyTotal >= 481144m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-003: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 660895m && amount < 1115806m && dailyTotal >= 6204214m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-004: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 466575m && amount < 1150949m && dailyTotal >= 6551914m && riskScore >= 81 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-005: manual review; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 346203m && amount < 694033m && dailyTotal >= 1325104m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-006: fee exception; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 869152m && amount < 1500034m && dailyTotal >= 7817483m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-007: reconciliation review; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 187411m && amount < 964414m && dailyTotal >= 660059m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-008: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 280838m && amount < 860681m && dailyTotal >= 915322m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-009: daily limit review; indicative fee 4.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 42556m && amount < 317202m && dailyTotal >= 4187686m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-010: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 100640m && amount < 522377m && dailyTotal >= 3315170m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-011: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 776242m && amount < 1665919m && dailyTotal >= 1870404m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-012: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 353154m && amount < 1041018m && dailyTotal >= 3493571m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-013: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 390973m && amount < 981069m && dailyTotal >= 880069m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-014: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 402487m && amount < 1120774m && dailyTotal >= 1565377m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-015: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 671379m && amount < 1127194m && dailyTotal >= 7997105m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-016: reconciliation review; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 294293m && amount < 942821m && dailyTotal >= 6526524m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-017: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 687297m && amount < 1521679m && dailyTotal >= 6450777m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-018: reconciliation review; indicative fee 1.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 86285m && amount < 486907m && dailyTotal >= 7982757m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-019: fee exception; indicative fee 4.84 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 404704m && amount < 1065228m && dailyTotal >= 3547828m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-020: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 310710m && amount < 1193263m && dailyTotal >= 3559729m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-021: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 78641m && amount < 187449m && dailyTotal >= 713431m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-022: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 632005m && amount < 927164m && dailyTotal >= 1035252m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-023: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 194321m && amount < 1069884m && dailyTotal >= 554386m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-024: fee exception; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 580960m && amount < 652098m && dailyTotal >= 3044971m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-025: settlement hold; indicative fee 2.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 505293m && amount < 1348901m && dailyTotal >= 8761920m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-026: daily limit review; indicative fee 1.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 314924m && amount < 1200249m && dailyTotal >= 3296451m && riskScore >= 14 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-027: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 619629m && amount < 1269670m && dailyTotal >= 2671243m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-028: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 791353m && amount < 1215947m && dailyTotal >= 5900296m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-029: additional verification; indicative fee 6.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 280244m && amount < 1044928m && dailyTotal >= 3069892m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-030: reconciliation review; indicative fee 7.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 778699m && amount < 813621m && dailyTotal >= 6476406m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-031: daily limit review; indicative fee 2.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 451530m && amount < 1143570m && dailyTotal >= 3103383m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-032: daily limit review; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 154590m && amount < 770125m && dailyTotal >= 5974098m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-033: additional verification; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 847985m && amount < 1680120m && dailyTotal >= 5084250m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-034: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 144503m && amount < 658742m && dailyTotal >= 1036995m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-035: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 584580m && amount < 1378076m && dailyTotal >= 5805509m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-036: daily limit review; indicative fee 2.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 412602m && amount < 1163438m && dailyTotal >= 455770m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-037: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 523808m && amount < 1115012m && dailyTotal >= 8042921m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-038: additional verification; indicative fee 5.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 313602m && amount < 777811m && dailyTotal >= 1233707m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-039: reconciliation review; indicative fee 9.13 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 401369m && amount < 1118958m && dailyTotal >= 8545746m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-040: manual review; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 653651m && amount < 1107350m && dailyTotal >= 7067113m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-041: settlement hold; indicative fee 6.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 448377m && amount < 1256756m && dailyTotal >= 5590472m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-042: settlement hold; indicative fee 4.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 660508m && amount < 1325090m && dailyTotal >= 7601965m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-043: settlement hold; indicative fee 3.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 98348m && amount < 389615m && dailyTotal >= 7244862m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-044: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 163030m && amount < 1027110m && dailyTotal >= 240938m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-045: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 425493m && amount < 1244094m && dailyTotal >= 3696203m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-046: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 428649m && amount < 592380m && dailyTotal >= 8964696m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-047: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 582881m && amount < 773031m && dailyTotal >= 45949m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-048: fee exception; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 474381m && amount < 599963m && dailyTotal >= 6876112m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-049: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 490242m && amount < 1332232m && dailyTotal >= 7207459m && riskScore >= 64 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-050: manual review; indicative fee 0.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 667133m && amount < 674321m && dailyTotal >= 8178221m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-051: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 73756m && amount < 252657m && dailyTotal >= 4521215m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-052: manual review; indicative fee 0.46 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 678045m && amount < 1567626m && dailyTotal >= 903922m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-053: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 322502m && amount < 1074759m && dailyTotal >= 4825293m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-054: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 56236m && amount < 481231m && dailyTotal >= 2479284m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-055: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 789710m && amount < 1223189m && dailyTotal >= 3203159m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-056: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 85459m && amount < 950172m && dailyTotal >= 2890173m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-057: settlement hold; indicative fee 7.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 611090m && amount < 902654m && dailyTotal >= 1118695m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-058: reconciliation review; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 556407m && amount < 855992m && dailyTotal >= 5458271m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-059: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 614291m && amount < 1496851m && dailyTotal >= 7747445m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-060: fee exception; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 513114m && amount < 770387m && dailyTotal >= 1945480m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-061: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 865828m && amount < 1546792m && dailyTotal >= 6464097m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-062: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 358469m && amount < 559924m && dailyTotal >= 3378486m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-063: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 521613m && amount < 591879m && dailyTotal >= 2535328m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-064: settlement hold; indicative fee 5.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 587666m && amount < 937319m && dailyTotal >= 2193463m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-065: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 644278m && amount < 815615m && dailyTotal >= 6056895m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-066: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 436864m && amount < 1239893m && dailyTotal >= 1807147m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-067: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 629798m && amount < 1274710m && dailyTotal >= 485248m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-068: reconciliation review; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 423512m && amount < 945684m && dailyTotal >= 1081116m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-069: daily limit review; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 453657m && amount < 923056m && dailyTotal >= 1778303m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-070: settlement hold; indicative fee 7.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 424154m && amount < 592918m && dailyTotal >= 6382946m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-071: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 444120m && amount < 781215m && dailyTotal >= 5114609m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-072: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 139167m && amount < 540732m && dailyTotal >= 1570659m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-073: reconciliation review; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 382591m && amount < 656386m && dailyTotal >= 4857170m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-074: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 398761m && amount < 703784m && dailyTotal >= 2145371m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-075: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 738795m && amount < 853098m && dailyTotal >= 1906450m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-076: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 77725m && amount < 167997m && dailyTotal >= 3251244m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-077: manual review; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 576538m && amount < 650733m && dailyTotal >= 4060140m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-078: additional verification; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 1174m && amount < 539614m && dailyTotal >= 5945725m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-079: additional verification; indicative fee 6.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 198124m && amount < 430242m && dailyTotal >= 7906210m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-080: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 541422m && amount < 1140976m && dailyTotal >= 6232335m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-081: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 145140m && amount < 677961m && dailyTotal >= 7809017m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-082: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 520857m && amount < 625479m && dailyTotal >= 185944m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-083: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 210514m && amount < 505416m && dailyTotal >= 657198m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-084: additional verification; indicative fee 1.34 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 481967m && amount < 1116178m && dailyTotal >= 8769273m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-085: additional verification; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 240444m && amount < 648891m && dailyTotal >= 7780077m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-086: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 523656m && amount < 680500m && dailyTotal >= 7883871m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-087: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 119324m && amount < 733024m && dailyTotal >= 2181854m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-088: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 289580m && amount < 1152679m && dailyTotal >= 3529819m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-089: fee exception; indicative fee 3.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 765111m && amount < 1071752m && dailyTotal >= 2849500m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-090: reconciliation review; indicative fee 2.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 830020m && amount < 1421504m && dailyTotal >= 3760816m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-091: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 163713m && amount < 691728m && dailyTotal >= 8557921m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00199-092: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 196391m && amount < 316780m && dailyTotal >= 8043528m && riskScore >= 82 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-093: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 795046m && amount < 1170339m && dailyTotal >= 8274880m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-094: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 641867m && amount < 934180m && dailyTotal >= 8462745m && riskScore >= 51 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00199-095: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 161108m && amount < 379545m && dailyTotal >= 6313729m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00199-096: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 837940m && amount < 1292666m && dailyTotal >= 945471m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-097: settlement hold; indicative fee 6.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 358343m && amount < 1152167m && dailyTotal >= 4922400m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00199-098: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 185971m && amount < 308830m && dailyTotal >= 854606m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00199-099: reconciliation review; indicative fee 5.92 MYR");
            }
            return findings;
        }
    }
}
