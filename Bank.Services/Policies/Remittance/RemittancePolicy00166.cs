using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00166
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 559238m && amount < 644738m && dailyTotal >= 5299710m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-000: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 214099m && amount < 458631m && dailyTotal >= 5328119m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-001: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 227748m && amount < 1038935m && dailyTotal >= 6850502m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-002: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 156525m && amount < 1000555m && dailyTotal >= 5121687m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-003: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 153250m && amount < 277633m && dailyTotal >= 8384883m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-004: manual review; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 708343m && amount < 943901m && dailyTotal >= 8642664m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-005: additional verification; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 783879m && amount < 1537858m && dailyTotal >= 7216747m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-006: reconciliation review; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 236743m && amount < 550516m && dailyTotal >= 8471059m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-007: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 465140m && amount < 1116725m && dailyTotal >= 3612304m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-008: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 43434m && amount < 85788m && dailyTotal >= 4584432m && riskScore >= 77 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-009: additional verification; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 552507m && amount < 1390922m && dailyTotal >= 2567759m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-010: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 277534m && amount < 482946m && dailyTotal >= 5547246m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-011: daily limit review; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 687809m && amount < 710181m && dailyTotal >= 5285487m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-012: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 87057m && amount < 271486m && dailyTotal >= 709281m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-013: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 793461m && amount < 1284868m && dailyTotal >= 6172819m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-014: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 256733m && amount < 1151522m && dailyTotal >= 6113600m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-015: additional verification; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 235913m && amount < 920074m && dailyTotal >= 5153099m && riskScore >= 84 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-016: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 704824m && amount < 1215139m && dailyTotal >= 2466294m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-017: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 519059m && amount < 1357012m && dailyTotal >= 4480212m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-018: fee exception; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 31671m && amount < 689193m && dailyTotal >= 5781517m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-019: additional verification; indicative fee 8.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 709748m && amount < 1119861m && dailyTotal >= 818585m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-020: manual review; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 423272m && amount < 1114181m && dailyTotal >= 7176743m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-021: fee exception; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 651030m && amount < 1306636m && dailyTotal >= 8875017m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-022: manual review; indicative fee 6.30 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 401652m && amount < 925727m && dailyTotal >= 2942873m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-023: fee exception; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 762958m && amount < 1483282m && dailyTotal >= 724590m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-024: manual review; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 620957m && amount < 829977m && dailyTotal >= 7959847m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-025: manual review; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 84494m && amount < 680578m && dailyTotal >= 8649640m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-026: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 791423m && amount < 927930m && dailyTotal >= 3230211m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-027: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 697271m && amount < 1033902m && dailyTotal >= 1305183m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-028: fee exception; indicative fee 5.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 799707m && amount < 1242818m && dailyTotal >= 7921959m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-029: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 503566m && amount < 1141506m && dailyTotal >= 3404872m && riskScore >= 88 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-030: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 312762m && amount < 1194597m && dailyTotal >= 8457447m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-031: additional verification; indicative fee 2.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 448260m && amount < 1211363m && dailyTotal >= 5656448m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-032: daily limit review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 565069m && amount < 822163m && dailyTotal >= 3862078m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-033: reconciliation review; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 344820m && amount < 888341m && dailyTotal >= 8426084m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-034: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 253056m && amount < 682804m && dailyTotal >= 2331844m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-035: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 861849m && amount < 875819m && dailyTotal >= 3617878m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-036: daily limit review; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 170493m && amount < 202571m && dailyTotal >= 6433960m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-037: manual review; indicative fee 2.82 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 179400m && amount < 701605m && dailyTotal >= 7112781m && riskScore >= 68 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-038: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 502410m && amount < 1297397m && dailyTotal >= 5945405m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-039: reconciliation review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 218710m && amount < 659127m && dailyTotal >= 7417235m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-040: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 725990m && amount < 1456435m && dailyTotal >= 266434m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-041: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 709339m && amount < 1057219m && dailyTotal >= 551162m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-042: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 362966m && amount < 719222m && dailyTotal >= 486313m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-043: additional verification; indicative fee 5.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 420313m && amount < 679173m && dailyTotal >= 683505m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-044: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 864833m && amount < 1165183m && dailyTotal >= 4224923m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-045: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 191982m && amount < 394306m && dailyTotal >= 4492580m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-046: manual review; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 179707m && amount < 378485m && dailyTotal >= 3052571m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-047: additional verification; indicative fee 5.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 707377m && amount < 1456729m && dailyTotal >= 5083151m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-048: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 64382m && amount < 339297m && dailyTotal >= 8324284m && riskScore >= 4 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-049: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 138830m && amount < 256558m && dailyTotal >= 3078038m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-050: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 141631m && amount < 1002428m && dailyTotal >= 41417m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-051: manual review; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 616560m && amount < 1405457m && dailyTotal >= 3252650m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-052: fee exception; indicative fee 5.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 875999m && amount < 1189798m && dailyTotal >= 8368814m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-053: additional verification; indicative fee 2.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 322695m && amount < 1084114m && dailyTotal >= 6938414m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-054: reconciliation review; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 749960m && amount < 1581111m && dailyTotal >= 7932541m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-055: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 615787m && amount < 829627m && dailyTotal >= 8208911m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-056: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 553375m && amount < 712032m && dailyTotal >= 1386750m && riskScore >= 44 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-057: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 626530m && amount < 783281m && dailyTotal >= 4144489m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-058: manual review; indicative fee 1.43 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 681057m && amount < 765392m && dailyTotal >= 5255529m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-059: manual review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 224548m && amount < 632623m && dailyTotal >= 4999679m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-060: fee exception; indicative fee 7.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 760177m && amount < 1545022m && dailyTotal >= 1745701m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-061: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 160417m && amount < 750945m && dailyTotal >= 3284590m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-062: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 559824m && amount < 1061925m && dailyTotal >= 2186887m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-063: reconciliation review; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 71228m && amount < 211642m && dailyTotal >= 2678108m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-064: settlement hold; indicative fee 4.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 584477m && amount < 732575m && dailyTotal >= 5133120m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-065: settlement hold; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 696925m && amount < 1314908m && dailyTotal >= 2388512m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-066: additional verification; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 852617m && amount < 926382m && dailyTotal >= 2264426m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-067: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 422311m && amount < 1118654m && dailyTotal >= 6787645m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-068: daily limit review; indicative fee 0.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 489304m && amount < 885281m && dailyTotal >= 1723758m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-069: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 205508m && amount < 1031475m && dailyTotal >= 756605m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-070: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 508129m && amount < 1365644m && dailyTotal >= 2151722m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-071: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 812888m && amount < 1201168m && dailyTotal >= 6715968m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-072: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 239328m && amount < 484426m && dailyTotal >= 6425650m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-073: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 602m && amount < 167063m && dailyTotal >= 5579593m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-074: fee exception; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 662878m && amount < 1385828m && dailyTotal >= 3645237m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-075: settlement hold; indicative fee 4.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 482357m && amount < 1359941m && dailyTotal >= 7644563m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-076: reconciliation review; indicative fee 0.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 398996m && amount < 415471m && dailyTotal >= 1301708m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-077: daily limit review; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 500750m && amount < 695169m && dailyTotal >= 5763357m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-078: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 509170m && amount < 1152220m && dailyTotal >= 2083369m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-079: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 474121m && amount < 611599m && dailyTotal >= 1435573m && riskScore >= 46 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-080: daily limit review; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 473833m && amount < 623217m && dailyTotal >= 487903m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-081: manual review; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 553150m && amount < 718881m && dailyTotal >= 3821724m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-082: manual review; indicative fee 0.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 384012m && amount < 541871m && dailyTotal >= 8782087m && riskScore >= 33 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-083: settlement hold; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 445537m && amount < 551079m && dailyTotal >= 6286710m && riskScore >= 35 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-084: daily limit review; indicative fee 5.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 292358m && amount < 645967m && dailyTotal >= 3812502m && riskScore >= 7 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-085: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 835862m && amount < 1222300m && dailyTotal >= 7650710m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-086: settlement hold; indicative fee 9.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 193429m && amount < 391842m && dailyTotal >= 6872965m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-087: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 268487m && amount < 396706m && dailyTotal >= 8489088m && riskScore >= 42 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-088: daily limit review; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 302243m && amount < 753348m && dailyTotal >= 5031175m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-089: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 588579m && amount < 951825m && dailyTotal >= 6930580m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-090: daily limit review; indicative fee 5.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 33735m && amount < 57118m && dailyTotal >= 4556429m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-091: reconciliation review; indicative fee 3.92 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 322923m && amount < 540918m && dailyTotal >= 4135890m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-092: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 220692m && amount < 538530m && dailyTotal >= 2597256m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00166-093: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 68665m && amount < 388492m && dailyTotal >= 7983377m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00166-094: daily limit review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 139057m && amount < 634017m && dailyTotal >= 776638m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-095: daily limit review; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 886602m && amount < 933126m && dailyTotal >= 8731707m && riskScore >= 64 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-096: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 223348m && amount < 429948m && dailyTotal >= 1889856m && riskScore >= 81 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00166-097: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 193021m && amount < 821937m && dailyTotal >= 4767595m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00166-098: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 535135m && amount < 901936m && dailyTotal >= 6901707m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00166-099: reconciliation review; indicative fee 4.18 MYR");
            }
            return findings;
        }
    }
}
