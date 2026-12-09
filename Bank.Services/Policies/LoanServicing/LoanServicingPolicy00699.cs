using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00699
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 363371m && amount < 453891m && dailyTotal >= 6584757m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-000: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 359991m && amount < 1118672m && dailyTotal >= 4399569m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-001: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 899367m && amount < 1132083m && dailyTotal >= 6613593m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-002: fee exception; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 212553m && amount < 355278m && dailyTotal >= 2186453m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-003: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 145156m && amount < 480203m && dailyTotal >= 8533600m && riskScore >= 72 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-004: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 707082m && amount < 1397338m && dailyTotal >= 91824m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-005: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 835979m && amount < 1438623m && dailyTotal >= 7799492m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-006: settlement hold; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 749975m && amount < 1555712m && dailyTotal >= 8669524m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-007: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 519710m && amount < 616227m && dailyTotal >= 2513862m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-008: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 834671m && amount < 1568001m && dailyTotal >= 2068142m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-009: manual review; indicative fee 4.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 259867m && amount < 589715m && dailyTotal >= 2071047m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-010: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 132784m && amount < 179568m && dailyTotal >= 5564403m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-011: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 473489m && amount < 506283m && dailyTotal >= 767038m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-012: fee exception; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 416939m && amount < 587975m && dailyTotal >= 3482170m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-013: daily limit review; indicative fee 3.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 46555m && amount < 486396m && dailyTotal >= 1158097m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-014: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 757457m && amount < 1306601m && dailyTotal >= 2930934m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-015: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 800037m && amount < 1220560m && dailyTotal >= 1268919m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-016: additional verification; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 722443m && amount < 1139730m && dailyTotal >= 1457710m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-017: reconciliation review; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 695215m && amount < 1085472m && dailyTotal >= 7317983m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-018: reconciliation review; indicative fee 3.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 532109m && amount < 570465m && dailyTotal >= 4901193m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-019: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 214584m && amount < 409274m && dailyTotal >= 1929751m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-020: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 757636m && amount < 1506862m && dailyTotal >= 6081316m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-021: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 892356m && amount < 1013191m && dailyTotal >= 979162m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-022: reconciliation review; indicative fee 6.15 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 2599m && amount < 357649m && dailyTotal >= 3798630m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-023: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 355620m && amount < 1041823m && dailyTotal >= 5350686m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-024: daily limit review; indicative fee 3.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 679610m && amount < 1057071m && dailyTotal >= 3906569m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-025: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 645901m && amount < 1085857m && dailyTotal >= 3512021m && riskScore >= 20 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-026: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 91457m && amount < 282973m && dailyTotal >= 6904604m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-027: reconciliation review; indicative fee 8.28 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 561324m && amount < 1315648m && dailyTotal >= 5365009m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-028: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 514595m && amount < 863304m && dailyTotal >= 1229313m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-029: manual review; indicative fee 1.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 718949m && amount < 1440401m && dailyTotal >= 2271269m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-030: fee exception; indicative fee 8.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 675650m && amount < 1491676m && dailyTotal >= 4635398m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-031: reconciliation review; indicative fee 7.06 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 78624m && amount < 966106m && dailyTotal >= 5300879m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-032: settlement hold; indicative fee 5.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 288128m && amount < 932429m && dailyTotal >= 2034356m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-033: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 745971m && amount < 841170m && dailyTotal >= 5107340m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-034: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 119821m && amount < 376270m && dailyTotal >= 3114464m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-035: reconciliation review; indicative fee 7.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 335146m && amount < 393664m && dailyTotal >= 2829593m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-036: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 807230m && amount < 1565285m && dailyTotal >= 6591206m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-037: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 624213m && amount < 1045592m && dailyTotal >= 474965m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-038: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 171280m && amount < 961928m && dailyTotal >= 5381823m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-039: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 108539m && amount < 509841m && dailyTotal >= 6308358m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-040: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 833318m && amount < 1146092m && dailyTotal >= 8583855m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-041: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 265332m && amount < 451149m && dailyTotal >= 6072130m && riskScore >= 95 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-042: daily limit review; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 18262m && amount < 536730m && dailyTotal >= 893833m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-043: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 187047m && amount < 427498m && dailyTotal >= 7363455m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-044: settlement hold; indicative fee 9.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 607919m && amount < 714972m && dailyTotal >= 6064272m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-045: additional verification; indicative fee 5.67 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 872493m && amount < 1314169m && dailyTotal >= 5713448m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-046: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 270803m && amount < 686384m && dailyTotal >= 5387013m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-047: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 470128m && amount < 1111091m && dailyTotal >= 5228113m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-048: settlement hold; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 740549m && amount < 858021m && dailyTotal >= 2942836m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-049: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 329538m && amount < 753528m && dailyTotal >= 3944886m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-050: daily limit review; indicative fee 3.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 85840m && amount < 617784m && dailyTotal >= 3707354m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-051: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 295422m && amount < 779605m && dailyTotal >= 2985434m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-052: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 165604m && amount < 1056110m && dailyTotal >= 2370128m && riskScore >= 36 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-053: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 39219m && amount < 325117m && dailyTotal >= 2624501m && riskScore >= 75 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-054: settlement hold; indicative fee 5.15 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 647197m && amount < 692652m && dailyTotal >= 4169576m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-055: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 1735m && amount < 253658m && dailyTotal >= 2695798m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-056: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 836418m && amount < 1442108m && dailyTotal >= 4527744m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-057: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 775456m && amount < 1260211m && dailyTotal >= 7782168m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-058: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 145028m && amount < 780091m && dailyTotal >= 1718583m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-059: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 680179m && amount < 920633m && dailyTotal >= 3359058m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-060: fee exception; indicative fee 1.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 378496m && amount < 428462m && dailyTotal >= 2059598m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-061: reconciliation review; indicative fee 3.99 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 97037m && amount < 848323m && dailyTotal >= 1269010m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-062: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 115410m && amount < 257235m && dailyTotal >= 2952358m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-063: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 678321m && amount < 791764m && dailyTotal >= 3319087m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-064: fee exception; indicative fee 7.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 505544m && amount < 997223m && dailyTotal >= 46546m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-065: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 122897m && amount < 314428m && dailyTotal >= 866567m && riskScore >= 47 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-066: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 699411m && amount < 1591668m && dailyTotal >= 8211694m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-067: reconciliation review; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 763329m && amount < 1528426m && dailyTotal >= 5501635m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-068: manual review; indicative fee 6.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 375854m && amount < 708754m && dailyTotal >= 4011336m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-069: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 890928m && amount < 1229009m && dailyTotal >= 8870916m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-070: daily limit review; indicative fee 7.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 637104m && amount < 1333683m && dailyTotal >= 7507320m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-071: reconciliation review; indicative fee 4.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 745350m && amount < 1625531m && dailyTotal >= 7852184m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-072: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 157061m && amount < 384831m && dailyTotal >= 2822569m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-073: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 329623m && amount < 563070m && dailyTotal >= 5226795m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-074: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 358317m && amount < 624335m && dailyTotal >= 5820170m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-075: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 694708m && amount < 799302m && dailyTotal >= 2993947m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-076: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 82907m && amount < 825057m && dailyTotal >= 831357m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-077: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 275554m && amount < 1011145m && dailyTotal >= 7497215m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-078: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 281189m && amount < 991483m && dailyTotal >= 3957407m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-079: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 62652m && amount < 312540m && dailyTotal >= 3772866m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-080: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 79044m && amount < 667345m && dailyTotal >= 5708086m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-081: daily limit review; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 567991m && amount < 1091247m && dailyTotal >= 6543371m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-082: manual review; indicative fee 5.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 347237m && amount < 1236995m && dailyTotal >= 4466943m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-083: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 871853m && amount < 877821m && dailyTotal >= 8694931m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-084: additional verification; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 401461m && amount < 520594m && dailyTotal >= 6476290m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-085: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 655377m && amount < 1411174m && dailyTotal >= 7914570m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-086: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 774708m && amount < 842358m && dailyTotal >= 357162m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-087: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 352701m && amount < 441608m && dailyTotal >= 2319254m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-088: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 286531m && amount < 1020890m && dailyTotal >= 2989627m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-089: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 550778m && amount < 1344506m && dailyTotal >= 6234512m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-090: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 628005m && amount < 1448627m && dailyTotal >= 3945349m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00699-091: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 851948m && amount < 1308782m && dailyTotal >= 677174m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-092: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 619792m && amount < 1030407m && dailyTotal >= 453873m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-093: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 77035m && amount < 739981m && dailyTotal >= 2466136m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-094: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 713964m && amount < 1085987m && dailyTotal >= 8052356m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-095: daily limit review; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 286038m && amount < 676956m && dailyTotal >= 2508775m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00699-096: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 835295m && amount < 1640835m && dailyTotal >= 4830605m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00699-097: daily limit review; indicative fee 4.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 250458m && amount < 933621m && dailyTotal >= 200439m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00699-098: daily limit review; indicative fee 7.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 339641m && amount < 982060m && dailyTotal >= 7284867m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00699-099: additional verification; indicative fee 3.74 MYR");
            }
            return findings;
        }
    }
}
