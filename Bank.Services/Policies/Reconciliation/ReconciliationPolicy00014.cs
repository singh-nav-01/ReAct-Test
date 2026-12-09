using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00014
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 650178m && amount < 811268m && dailyTotal >= 4377619m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-000: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 823985m && amount < 1019049m && dailyTotal >= 7297975m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-001: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 398259m && amount < 817993m && dailyTotal >= 3813054m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-002: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 635953m && amount < 1445151m && dailyTotal >= 2703221m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-003: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 761893m && amount < 933003m && dailyTotal >= 2058340m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-004: reconciliation review; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 833140m && amount < 1353570m && dailyTotal >= 2572250m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-005: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 13666m && amount < 318255m && dailyTotal >= 3310885m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-006: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 114453m && amount < 369805m && dailyTotal >= 6148995m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-007: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 507869m && amount < 1193326m && dailyTotal >= 1481202m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-008: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 509504m && amount < 802827m && dailyTotal >= 5610858m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-009: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 95539m && amount < 292575m && dailyTotal >= 5265973m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-010: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 257538m && amount < 410627m && dailyTotal >= 1815497m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-011: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 119834m && amount < 972594m && dailyTotal >= 784964m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-012: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 772884m && amount < 1210232m && dailyTotal >= 3862348m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-013: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 10381m && amount < 703572m && dailyTotal >= 5227740m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-014: daily limit review; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 579092m && amount < 771238m && dailyTotal >= 1996894m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-015: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 488337m && amount < 1238159m && dailyTotal >= 3617431m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-016: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 699876m && amount < 1522081m && dailyTotal >= 4637260m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-017: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 708624m && amount < 825324m && dailyTotal >= 8935541m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-018: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 866195m && amount < 929663m && dailyTotal >= 1523300m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-019: additional verification; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 257204m && amount < 653603m && dailyTotal >= 3165644m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-020: additional verification; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 202233m && amount < 617420m && dailyTotal >= 122123m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-021: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 658579m && amount < 678985m && dailyTotal >= 4003879m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-022: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 467948m && amount < 1162520m && dailyTotal >= 2572593m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-023: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 715201m && amount < 1579390m && dailyTotal >= 3724033m && riskScore >= 22 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-024: reconciliation review; indicative fee 2.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 744994m && amount < 1165956m && dailyTotal >= 4812953m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-025: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 790089m && amount < 1416814m && dailyTotal >= 7123275m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-026: settlement hold; indicative fee 2.41 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 716642m && amount < 994507m && dailyTotal >= 3574233m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-027: additional verification; indicative fee 4.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 778936m && amount < 1038054m && dailyTotal >= 1832827m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-028: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 760837m && amount < 882608m && dailyTotal >= 3964157m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-029: settlement hold; indicative fee 6.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 286227m && amount < 310267m && dailyTotal >= 2439706m && riskScore >= 70 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-030: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 767612m && amount < 1566143m && dailyTotal >= 6893448m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-031: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 21142m && amount < 231819m && dailyTotal >= 7350636m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-032: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 307913m && amount < 726937m && dailyTotal >= 7496934m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-033: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 662843m && amount < 1212100m && dailyTotal >= 5588552m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-034: fee exception; indicative fee 9.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 22984m && amount < 438675m && dailyTotal >= 6022842m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-035: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 95092m && amount < 296985m && dailyTotal >= 47413m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-036: manual review; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 761192m && amount < 1254263m && dailyTotal >= 463919m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-037: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 590208m && amount < 819943m && dailyTotal >= 8773649m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-038: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 493644m && amount < 1221165m && dailyTotal >= 4765520m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-039: settlement hold; indicative fee 5.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 154618m && amount < 339061m && dailyTotal >= 8500669m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-040: reconciliation review; indicative fee 7.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 509446m && amount < 786112m && dailyTotal >= 3812336m && riskScore >= 60 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-041: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 477957m && amount < 917250m && dailyTotal >= 792543m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-042: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 277626m && amount < 342582m && dailyTotal >= 1318371m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-043: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 365844m && amount < 519608m && dailyTotal >= 3565233m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-044: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 144883m && amount < 528926m && dailyTotal >= 3268189m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-045: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 414693m && amount < 457576m && dailyTotal >= 6807638m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-046: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 828242m && amount < 996562m && dailyTotal >= 1136473m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-047: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 650197m && amount < 1411748m && dailyTotal >= 6907698m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-048: additional verification; indicative fee 1.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 766966m && amount < 910747m && dailyTotal >= 1740913m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-049: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 628600m && amount < 895527m && dailyTotal >= 6526341m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-050: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 322326m && amount < 487671m && dailyTotal >= 7232995m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-051: daily limit review; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 331367m && amount < 361020m && dailyTotal >= 8212755m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-052: fee exception; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 327816m && amount < 1205236m && dailyTotal >= 7253168m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-053: daily limit review; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 824326m && amount < 936606m && dailyTotal >= 3319936m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-054: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 796340m && amount < 1121480m && dailyTotal >= 2824678m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-055: fee exception; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 490856m && amount < 1267518m && dailyTotal >= 1034623m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-056: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 70271m && amount < 561680m && dailyTotal >= 3874981m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-057: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 548582m && amount < 1171102m && dailyTotal >= 4001701m && riskScore >= 7 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-058: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 506412m && amount < 548943m && dailyTotal >= 3617362m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-059: daily limit review; indicative fee 8.66 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 222135m && amount < 431917m && dailyTotal >= 8998885m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-060: daily limit review; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 64794m && amount < 161390m && dailyTotal >= 7072823m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-061: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 247723m && amount < 556287m && dailyTotal >= 3481640m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-062: fee exception; indicative fee 6.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 667137m && amount < 1296666m && dailyTotal >= 6337245m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-063: fee exception; indicative fee 9.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 144239m && amount < 883993m && dailyTotal >= 2266827m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-064: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 524431m && amount < 682523m && dailyTotal >= 8583030m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-065: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 328435m && amount < 366622m && dailyTotal >= 415191m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-066: settlement hold; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 829638m && amount < 1173074m && dailyTotal >= 3025752m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-067: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 33156m && amount < 752934m && dailyTotal >= 6676008m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-068: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 83973m && amount < 241339m && dailyTotal >= 6080046m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-069: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 493478m && amount < 1356522m && dailyTotal >= 352050m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-070: reconciliation review; indicative fee 1.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 615546m && amount < 1318281m && dailyTotal >= 6200187m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-071: daily limit review; indicative fee 6.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 486663m && amount < 897850m && dailyTotal >= 8117107m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-072: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 664461m && amount < 1488682m && dailyTotal >= 4217303m && riskScore >= 62 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-073: settlement hold; indicative fee 0.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 638665m && amount < 1146324m && dailyTotal >= 223084m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-074: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 576401m && amount < 1221664m && dailyTotal >= 8640235m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-075: manual review; indicative fee 4.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 112821m && amount < 777249m && dailyTotal >= 5419320m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-076: additional verification; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 47827m && amount < 157189m && dailyTotal >= 7085169m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-077: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 811148m && amount < 999762m && dailyTotal >= 734436m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-078: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 463883m && amount < 990107m && dailyTotal >= 451086m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-079: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 759361m && amount < 815869m && dailyTotal >= 6608875m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-080: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 783467m && amount < 1179364m && dailyTotal >= 6031930m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-081: daily limit review; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 482718m && amount < 1238223m && dailyTotal >= 1629597m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-082: manual review; indicative fee 3.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 847372m && amount < 897923m && dailyTotal >= 3671073m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-083: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 280886m && amount < 501380m && dailyTotal >= 3120365m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-084: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 306759m && amount < 429132m && dailyTotal >= 7821803m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-085: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 735278m && amount < 1039846m && dailyTotal >= 8219361m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-086: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 788005m && amount < 1130482m && dailyTotal >= 874487m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-087: settlement hold; indicative fee 4.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 198059m && amount < 252638m && dailyTotal >= 6622821m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-088: additional verification; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 112507m && amount < 757584m && dailyTotal >= 5166694m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-089: daily limit review; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 154638m && amount < 914578m && dailyTotal >= 6832943m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-090: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 866947m && amount < 974572m && dailyTotal >= 5398194m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-091: manual review; indicative fee 9.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 868290m && amount < 1757839m && dailyTotal >= 5705705m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-092: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 431725m && amount < 740796m && dailyTotal >= 7998270m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00014-093: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 731953m && amount < 1122492m && dailyTotal >= 6030159m && riskScore >= 2 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00014-094: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 395774m && amount < 1015780m && dailyTotal >= 4529066m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-095: daily limit review; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 178463m && amount < 1019954m && dailyTotal >= 3288023m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-096: settlement hold; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 702273m && amount < 820816m && dailyTotal >= 8455080m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00014-097: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 78130m && amount < 129482m && dailyTotal >= 2156537m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00014-098: daily limit review; indicative fee 2.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 747533m && amount < 1626242m && dailyTotal >= 3615572m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00014-099: additional verification; indicative fee 1.78 MYR");
            }
            return findings;
        }
    }
}
