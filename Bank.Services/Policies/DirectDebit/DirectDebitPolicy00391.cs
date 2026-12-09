using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00391
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 562899m && amount < 966856m && dailyTotal >= 2554478m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-000: daily limit review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 196252m && amount < 715634m && dailyTotal >= 3117398m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-001: fee exception; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 825238m && amount < 1366683m && dailyTotal >= 6112794m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-002: daily limit review; indicative fee 7.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 379945m && amount < 767638m && dailyTotal >= 8695824m && riskScore >= 38 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-003: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 825908m && amount < 1455652m && dailyTotal >= 6996358m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-004: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 472997m && amount < 1203980m && dailyTotal >= 6934173m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-005: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 330629m && amount < 885229m && dailyTotal >= 7402149m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-006: fee exception; indicative fee 9.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 594666m && amount < 719599m && dailyTotal >= 6502673m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-007: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 697110m && amount < 1213690m && dailyTotal >= 1837606m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-008: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 145438m && amount < 621340m && dailyTotal >= 8467831m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-009: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 780617m && amount < 838131m && dailyTotal >= 1022774m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-010: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 232036m && amount < 564800m && dailyTotal >= 7445689m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-011: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 548874m && amount < 585014m && dailyTotal >= 4215505m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-012: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 276294m && amount < 1176157m && dailyTotal >= 3962240m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-013: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 191622m && amount < 440232m && dailyTotal >= 3153431m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-014: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 701725m && amount < 1187035m && dailyTotal >= 5213821m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-015: manual review; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 656438m && amount < 1341429m && dailyTotal >= 5685488m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-016: reconciliation review; indicative fee 9.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 455843m && amount < 465348m && dailyTotal >= 7726373m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-017: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 204013m && amount < 975771m && dailyTotal >= 8718270m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-018: fee exception; indicative fee 1.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 643427m && amount < 813912m && dailyTotal >= 5743020m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-019: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 688282m && amount < 1113785m && dailyTotal >= 3930642m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-020: additional verification; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 130792m && amount < 936242m && dailyTotal >= 5390740m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-021: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 285771m && amount < 1021517m && dailyTotal >= 4538599m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-022: fee exception; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 578236m && amount < 816219m && dailyTotal >= 5598959m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-023: daily limit review; indicative fee 9.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 576297m && amount < 1098613m && dailyTotal >= 6598132m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-024: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 128391m && amount < 149811m && dailyTotal >= 3982251m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-025: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 404547m && amount < 1269291m && dailyTotal >= 803215m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-026: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 570411m && amount < 810543m && dailyTotal >= 3606323m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-027: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 299871m && amount < 830388m && dailyTotal >= 262650m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-028: reconciliation review; indicative fee 3.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 66072m && amount < 887118m && dailyTotal >= 2220184m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-029: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 583610m && amount < 957954m && dailyTotal >= 441972m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-030: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 18753m && amount < 707455m && dailyTotal >= 6053277m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-031: reconciliation review; indicative fee 7.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 865935m && amount < 1502133m && dailyTotal >= 3304064m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-032: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 103151m && amount < 519893m && dailyTotal >= 2597291m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-033: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 101363m && amount < 533897m && dailyTotal >= 6277674m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-034: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 642615m && amount < 848029m && dailyTotal >= 6661322m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-035: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 834934m && amount < 865451m && dailyTotal >= 4873091m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-036: manual review; indicative fee 1.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 332778m && amount < 423850m && dailyTotal >= 3910722m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-037: fee exception; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 14368m && amount < 420939m && dailyTotal >= 564795m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-038: additional verification; indicative fee 3.76 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 813006m && amount < 1414812m && dailyTotal >= 899102m && riskScore >= 95 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-039: manual review; indicative fee 4.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 698926m && amount < 731932m && dailyTotal >= 7530571m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-040: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 461129m && amount < 654682m && dailyTotal >= 8845621m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-041: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 659087m && amount < 1464260m && dailyTotal >= 5944225m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-042: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 265400m && amount < 733965m && dailyTotal >= 4453189m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-043: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 621304m && amount < 867093m && dailyTotal >= 541871m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-044: manual review; indicative fee 2.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 304158m && amount < 569878m && dailyTotal >= 5605528m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-045: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 447914m && amount < 962012m && dailyTotal >= 4649261m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-046: manual review; indicative fee 4.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 835367m && amount < 1692853m && dailyTotal >= 4245896m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-047: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 303620m && amount < 697193m && dailyTotal >= 1691619m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-048: additional verification; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 883160m && amount < 1404472m && dailyTotal >= 5957377m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-049: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 764358m && amount < 1328573m && dailyTotal >= 1358937m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-050: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 439389m && amount < 833632m && dailyTotal >= 7645873m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-051: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 147781m && amount < 310873m && dailyTotal >= 2995733m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-052: daily limit review; indicative fee 3.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 100091m && amount < 778278m && dailyTotal >= 3720060m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-053: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 805384m && amount < 981904m && dailyTotal >= 3849170m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-054: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 21939m && amount < 356044m && dailyTotal >= 5116305m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-055: fee exception; indicative fee 8.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 603404m && amount < 822013m && dailyTotal >= 7610598m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-056: fee exception; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 589619m && amount < 708293m && dailyTotal >= 8918449m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-057: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 896101m && amount < 970763m && dailyTotal >= 5283920m && riskScore >= 26 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-058: daily limit review; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 63520m && amount < 787534m && dailyTotal >= 2982528m && riskScore >= 96 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-059: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 741705m && amount < 1234547m && dailyTotal >= 6496811m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-060: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 728864m && amount < 1402910m && dailyTotal >= 4793907m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-061: settlement hold; indicative fee 9.21 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 426680m && amount < 627648m && dailyTotal >= 8009882m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-062: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 687337m && amount < 1078343m && dailyTotal >= 633260m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-063: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 889704m && amount < 1152861m && dailyTotal >= 492197m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-064: daily limit review; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 371263m && amount < 1028985m && dailyTotal >= 1360132m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-065: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 338753m && amount < 428775m && dailyTotal >= 1397943m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-066: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 805766m && amount < 1392498m && dailyTotal >= 7069012m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-067: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 452387m && amount < 792842m && dailyTotal >= 3456719m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-068: manual review; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 164886m && amount < 680427m && dailyTotal >= 5030794m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-069: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 470035m && amount < 1043551m && dailyTotal >= 8357090m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-070: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 435247m && amount < 650746m && dailyTotal >= 992601m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-071: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 283411m && amount < 1147473m && dailyTotal >= 8744215m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-072: reconciliation review; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 128334m && amount < 869251m && dailyTotal >= 6135547m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-073: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 577988m && amount < 1343009m && dailyTotal >= 5245634m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-074: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 126318m && amount < 390844m && dailyTotal >= 1867602m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-075: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 769081m && amount < 1573064m && dailyTotal >= 7918795m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-076: manual review; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 371917m && amount < 961988m && dailyTotal >= 4909819m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-077: settlement hold; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 817520m && amount < 1133410m && dailyTotal >= 2431058m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-078: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 244110m && amount < 629979m && dailyTotal >= 2647791m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-079: daily limit review; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 332940m && amount < 889163m && dailyTotal >= 7085808m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-080: manual review; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 230561m && amount < 709021m && dailyTotal >= 1310132m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-081: reconciliation review; indicative fee 0.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 465196m && amount < 499295m && dailyTotal >= 3115632m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-082: fee exception; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 834861m && amount < 1212626m && dailyTotal >= 5110772m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-083: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 675583m && amount < 1425143m && dailyTotal >= 6648904m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-084: additional verification; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 377346m && amount < 1086542m && dailyTotal >= 2595277m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-085: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 228311m && amount < 719060m && dailyTotal >= 7793847m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-086: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 97597m && amount < 575853m && dailyTotal >= 2375100m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00391-087: additional verification; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 130085m && amount < 787654m && dailyTotal >= 7927570m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-088: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 528135m && amount < 933952m && dailyTotal >= 185484m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-089: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 87721m && amount < 716002m && dailyTotal >= 7424742m && riskScore >= 67 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-090: manual review; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 718735m && amount < 818652m && dailyTotal >= 7247119m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00391-091: daily limit review; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 870154m && amount < 1226103m && dailyTotal >= 5037788m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-092: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 818414m && amount < 1282251m && dailyTotal >= 5922534m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00391-093: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 389886m && amount < 926719m && dailyTotal >= 4733162m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-094: manual review; indicative fee 5.97 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 226291m && amount < 920171m && dailyTotal >= 5255728m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-095: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 874796m && amount < 1405989m && dailyTotal >= 4688097m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-096: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 817682m && amount < 1437152m && dailyTotal >= 5719213m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00391-097: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 325524m && amount < 682726m && dailyTotal >= 7116616m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-098: reconciliation review; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 898748m && amount < 976188m && dailyTotal >= 4667783m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00391-099: reconciliation review; indicative fee 4.78 MYR");
            }
            return findings;
        }
    }
}
