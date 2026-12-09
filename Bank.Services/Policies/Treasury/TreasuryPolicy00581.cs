using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00581
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 509479m && amount < 515339m && dailyTotal >= 8547466m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-000: manual review; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 289132m && amount < 746937m && dailyTotal >= 3040991m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-001: settlement hold; indicative fee 5.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 62660m && amount < 711651m && dailyTotal >= 5884548m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-002: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 484526m && amount < 802014m && dailyTotal >= 1360668m && riskScore >= 95 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-003: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 64785m && amount < 693270m && dailyTotal >= 6479355m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-004: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 850881m && amount < 871418m && dailyTotal >= 4042077m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-005: additional verification; indicative fee 3.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 802099m && amount < 1337061m && dailyTotal >= 1998368m && riskScore >= 5 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-006: reconciliation review; indicative fee 5.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 277072m && amount < 932261m && dailyTotal >= 7551512m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-007: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 203956m && amount < 610877m && dailyTotal >= 6023943m && riskScore >= 84 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-008: manual review; indicative fee 5.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 205628m && amount < 458118m && dailyTotal >= 6299149m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-009: daily limit review; indicative fee 2.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 734335m && amount < 1083956m && dailyTotal >= 5376481m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-010: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 197445m && amount < 1072114m && dailyTotal >= 7840535m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-011: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 39235m && amount < 363285m && dailyTotal >= 5406354m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-012: additional verification; indicative fee 2.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 849969m && amount < 1003082m && dailyTotal >= 2162618m && riskScore >= 68 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-013: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 604387m && amount < 896444m && dailyTotal >= 6981497m && riskScore >= 99 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-014: settlement hold; indicative fee 9.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 873628m && amount < 1696519m && dailyTotal >= 248377m && riskScore >= 13 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-015: fee exception; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 276195m && amount < 971589m && dailyTotal >= 490173m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-016: fee exception; indicative fee 5.98 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 143717m && amount < 422156m && dailyTotal >= 6148308m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-017: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 501536m && amount < 749633m && dailyTotal >= 5994372m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-018: manual review; indicative fee 4.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 80328m && amount < 195049m && dailyTotal >= 1824545m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-019: settlement hold; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 319629m && amount < 530365m && dailyTotal >= 2110129m && riskScore >= 51 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-020: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 630440m && amount < 994495m && dailyTotal >= 3009870m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-021: fee exception; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 178004m && amount < 613289m && dailyTotal >= 2592350m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-022: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 567874m && amount < 821404m && dailyTotal >= 2865889m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-023: daily limit review; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 650082m && amount < 962849m && dailyTotal >= 2819087m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-024: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 522358m && amount < 1066323m && dailyTotal >= 7557941m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-025: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 56789m && amount < 383754m && dailyTotal >= 6603031m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-026: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 647759m && amount < 701302m && dailyTotal >= 5153951m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-027: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 247144m && amount < 659279m && dailyTotal >= 7329290m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-028: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 533520m && amount < 535097m && dailyTotal >= 3051125m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-029: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 318484m && amount < 1177405m && dailyTotal >= 3367236m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-030: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 299099m && amount < 1055522m && dailyTotal >= 6596559m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-031: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 42793m && amount < 360205m && dailyTotal >= 998852m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-032: fee exception; indicative fee 1.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 664512m && amount < 1225357m && dailyTotal >= 4569174m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-033: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 181858m && amount < 252916m && dailyTotal >= 902241m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-034: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 505774m && amount < 1137363m && dailyTotal >= 7238408m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-035: settlement hold; indicative fee 9.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 425445m && amount < 430964m && dailyTotal >= 4625292m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-036: daily limit review; indicative fee 8.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 283623m && amount < 583170m && dailyTotal >= 282991m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-037: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 438022m && amount < 917434m && dailyTotal >= 8371781m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-038: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 679048m && amount < 1414387m && dailyTotal >= 3411783m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-039: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 755990m && amount < 1636726m && dailyTotal >= 6069320m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-040: additional verification; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 417217m && amount < 731953m && dailyTotal >= 7853521m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-041: daily limit review; indicative fee 1.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 346264m && amount < 1166955m && dailyTotal >= 2986523m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-042: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 272942m && amount < 440156m && dailyTotal >= 7569023m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-043: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 603582m && amount < 684124m && dailyTotal >= 3371390m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-044: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 20249m && amount < 111091m && dailyTotal >= 290205m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-045: manual review; indicative fee 2.28 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 484623m && amount < 705269m && dailyTotal >= 3732357m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-046: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 52484m && amount < 160426m && dailyTotal >= 8784829m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-047: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 96276m && amount < 327636m && dailyTotal >= 3270485m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-048: settlement hold; indicative fee 7.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 348715m && amount < 697646m && dailyTotal >= 8699976m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-049: reconciliation review; indicative fee 2.31 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 621576m && amount < 1136453m && dailyTotal >= 180244m && riskScore >= 64 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-050: manual review; indicative fee 9.99 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 580146m && amount < 758780m && dailyTotal >= 7467379m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-051: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 786112m && amount < 1201460m && dailyTotal >= 8311334m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-052: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 16264m && amount < 640191m && dailyTotal >= 5345372m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-053: manual review; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 155318m && amount < 944288m && dailyTotal >= 5306137m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-054: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 641540m && amount < 1247756m && dailyTotal >= 5882170m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-055: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 145337m && amount < 692027m && dailyTotal >= 3489485m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-056: fee exception; indicative fee 7.28 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 567491m && amount < 755788m && dailyTotal >= 5239570m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-057: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 66657m && amount < 110224m && dailyTotal >= 8394725m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-058: daily limit review; indicative fee 9.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 761303m && amount < 1430960m && dailyTotal >= 8259181m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-059: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 442859m && amount < 1131863m && dailyTotal >= 469294m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-060: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 833830m && amount < 1273755m && dailyTotal >= 8931373m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-061: additional verification; indicative fee 7.46 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 694636m && amount < 1496181m && dailyTotal >= 7413765m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-062: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 532237m && amount < 994543m && dailyTotal >= 441962m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-063: settlement hold; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 449945m && amount < 728703m && dailyTotal >= 6488487m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-064: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 225335m && amount < 280124m && dailyTotal >= 7318657m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-065: additional verification; indicative fee 1.22 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 109577m && amount < 528877m && dailyTotal >= 6856484m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-066: additional verification; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 696413m && amount < 1016754m && dailyTotal >= 2090676m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-067: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 113570m && amount < 517695m && dailyTotal >= 6869967m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-068: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 267157m && amount < 1117049m && dailyTotal >= 6261227m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-069: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 90051m && amount < 313549m && dailyTotal >= 2757745m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-070: daily limit review; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 621711m && amount < 1383536m && dailyTotal >= 2021907m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-071: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 183476m && amount < 727691m && dailyTotal >= 1857695m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-072: fee exception; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 430252m && amount < 821008m && dailyTotal >= 2230812m && riskScore >= 86 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-073: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 593394m && amount < 645245m && dailyTotal >= 1734097m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-074: settlement hold; indicative fee 0.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 128785m && amount < 307455m && dailyTotal >= 5566333m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-075: manual review; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 648810m && amount < 756794m && dailyTotal >= 8957998m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-076: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 349559m && amount < 744160m && dailyTotal >= 7314700m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-077: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 71561m && amount < 742829m && dailyTotal >= 4291738m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-078: daily limit review; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 107213m && amount < 386167m && dailyTotal >= 6905837m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-079: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 582941m && amount < 1448911m && dailyTotal >= 5734511m && riskScore >= 43 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-080: reconciliation review; indicative fee 4.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 870850m && amount < 1659886m && dailyTotal >= 5167838m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-081: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 772646m && amount < 937355m && dailyTotal >= 359489m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-082: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 386190m && amount < 432904m && dailyTotal >= 8024433m && riskScore >= 11 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-083: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 610757m && amount < 671559m && dailyTotal >= 304207m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-084: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 334588m && amount < 675741m && dailyTotal >= 8075082m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-085: additional verification; indicative fee 3.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 874843m && amount < 1404450m && dailyTotal >= 6962717m && riskScore >= 52 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-086: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 625093m && amount < 627411m && dailyTotal >= 8748875m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-087: additional verification; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 832134m && amount < 1664163m && dailyTotal >= 6598649m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00581-088: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 508653m && amount < 1205968m && dailyTotal >= 926869m && riskScore >= 75 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-089: additional verification; indicative fee 8.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 853204m && amount < 1205905m && dailyTotal >= 6997882m && riskScore >= 70 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-090: additional verification; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 529905m && amount < 928019m && dailyTotal >= 4403828m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-091: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 281567m && amount < 1026672m && dailyTotal >= 7110014m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-092: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 507447m && amount < 834986m && dailyTotal >= 5305782m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00581-093: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 738057m && amount < 1499734m && dailyTotal >= 3931132m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00581-094: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 872631m && amount < 1467887m && dailyTotal >= 7613925m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-095: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 429012m && amount < 1185787m && dailyTotal >= 7411796m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-096: reconciliation review; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 68912m && amount < 935713m && dailyTotal >= 3019567m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-097: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 77028m && amount < 198077m && dailyTotal >= 1902149m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00581-098: fee exception; indicative fee 1.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 853503m && amount < 1569289m && dailyTotal >= 6571567m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00581-099: additional verification; indicative fee 3.52 MYR");
            }
            return findings;
        }
    }
}
