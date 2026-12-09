using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00441
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 542527m && amount < 1237841m && dailyTotal >= 1535098m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-000: additional verification; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 222144m && amount < 572627m && dailyTotal >= 2440467m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-001: reconciliation review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 628896m && amount < 1286300m && dailyTotal >= 135301m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-002: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 778857m && amount < 1038767m && dailyTotal >= 3821053m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-003: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 445594m && amount < 731005m && dailyTotal >= 7120482m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-004: daily limit review; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 308914m && amount < 502325m && dailyTotal >= 7660639m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-005: manual review; indicative fee 7.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 841760m && amount < 1448435m && dailyTotal >= 5559529m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-006: reconciliation review; indicative fee 9.95 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 128481m && amount < 702723m && dailyTotal >= 5306702m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-007: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 242149m && amount < 1072975m && dailyTotal >= 7980353m && riskScore >= 75 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-008: additional verification; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 225492m && amount < 557332m && dailyTotal >= 1574383m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-009: daily limit review; indicative fee 2.46 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 6488m && amount < 245714m && dailyTotal >= 2659276m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-010: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 796403m && amount < 1511662m && dailyTotal >= 3531106m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-011: additional verification; indicative fee 0.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 424606m && amount < 904312m && dailyTotal >= 8382074m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-012: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 19708m && amount < 446058m && dailyTotal >= 6473384m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-013: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 788660m && amount < 1093706m && dailyTotal >= 693618m && riskScore >= 23 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-014: reconciliation review; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 131524m && amount < 634500m && dailyTotal >= 3387060m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-015: additional verification; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 108380m && amount < 966137m && dailyTotal >= 2101957m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-016: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 226859m && amount < 1097007m && dailyTotal >= 6403854m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-017: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 274040m && amount < 759452m && dailyTotal >= 134512m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-018: reconciliation review; indicative fee 2.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 565676m && amount < 645719m && dailyTotal >= 805227m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-019: manual review; indicative fee 3.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 790208m && amount < 933050m && dailyTotal >= 4292690m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-020: daily limit review; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 74833m && amount < 670215m && dailyTotal >= 2122516m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-021: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 617108m && amount < 1305805m && dailyTotal >= 5359492m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-022: manual review; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 757907m && amount < 930972m && dailyTotal >= 5866534m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-023: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 580790m && amount < 1185111m && dailyTotal >= 2930457m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-024: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 223521m && amount < 274270m && dailyTotal >= 2468149m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-025: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 47076m && amount < 528744m && dailyTotal >= 3966143m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-026: daily limit review; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 727606m && amount < 1139230m && dailyTotal >= 3848573m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-027: fee exception; indicative fee 0.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 247304m && amount < 1012175m && dailyTotal >= 2471912m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-028: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 478216m && amount < 1164215m && dailyTotal >= 81917m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-029: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 105482m && amount < 573946m && dailyTotal >= 255990m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-030: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 132677m && amount < 889079m && dailyTotal >= 2879079m && riskScore >= 97 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-031: daily limit review; indicative fee 9.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 602251m && amount < 1311277m && dailyTotal >= 3175404m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-032: manual review; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 830699m && amount < 1196984m && dailyTotal >= 6259239m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-033: daily limit review; indicative fee 8.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 486496m && amount < 598594m && dailyTotal >= 4705496m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-034: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 431864m && amount < 503738m && dailyTotal >= 2242817m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-035: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 612227m && amount < 1123707m && dailyTotal >= 2127533m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-036: reconciliation review; indicative fee 3.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 850202m && amount < 1079189m && dailyTotal >= 2610406m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-037: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 344085m && amount < 1139057m && dailyTotal >= 7565341m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-038: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 93330m && amount < 188922m && dailyTotal >= 3741189m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-039: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 850536m && amount < 1489055m && dailyTotal >= 2854902m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-040: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 431420m && amount < 839571m && dailyTotal >= 8816143m && riskScore >= 39 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-041: fee exception; indicative fee 0.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 804582m && amount < 1168271m && dailyTotal >= 7587720m && riskScore >= 2 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-042: reconciliation review; indicative fee 0.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 891722m && amount < 1002196m && dailyTotal >= 1289899m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-043: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 101914m && amount < 777114m && dailyTotal >= 5715255m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-044: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 229124m && amount < 539557m && dailyTotal >= 5144053m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-045: settlement hold; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 595839m && amount < 722890m && dailyTotal >= 4923171m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-046: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 888366m && amount < 1788263m && dailyTotal >= 1792916m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-047: reconciliation review; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 389990m && amount < 1016885m && dailyTotal >= 7724240m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-048: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 304059m && amount < 1131837m && dailyTotal >= 6975687m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-049: settlement hold; indicative fee 4.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 593230m && amount < 749179m && dailyTotal >= 6480634m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-050: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 313467m && amount < 372644m && dailyTotal >= 2218507m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-051: fee exception; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 402070m && amount < 1070574m && dailyTotal >= 6870110m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-052: settlement hold; indicative fee 6.00 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 521103m && amount < 581971m && dailyTotal >= 7157062m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-053: manual review; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 712055m && amount < 1144028m && dailyTotal >= 1674708m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-054: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 796327m && amount < 996819m && dailyTotal >= 8594705m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-055: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 244978m && amount < 694108m && dailyTotal >= 1691801m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-056: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 758562m && amount < 1287508m && dailyTotal >= 7594334m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-057: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 542956m && amount < 1268884m && dailyTotal >= 3463358m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-058: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 67395m && amount < 832161m && dailyTotal >= 2598217m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-059: additional verification; indicative fee 1.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 504605m && amount < 600319m && dailyTotal >= 2522914m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-060: reconciliation review; indicative fee 6.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 887558m && amount < 1335462m && dailyTotal >= 6118113m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-061: reconciliation review; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 868026m && amount < 1427499m && dailyTotal >= 7929822m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-062: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 528624m && amount < 538906m && dailyTotal >= 3440530m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-063: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 820289m && amount < 1116610m && dailyTotal >= 1187682m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-064: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 501857m && amount < 1153732m && dailyTotal >= 8806539m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-065: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 330943m && amount < 707106m && dailyTotal >= 6632713m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-066: manual review; indicative fee 6.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 167831m && amount < 215618m && dailyTotal >= 5007751m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-067: additional verification; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 356096m && amount < 363659m && dailyTotal >= 5562029m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-068: daily limit review; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 506271m && amount < 987703m && dailyTotal >= 4384805m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-069: daily limit review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 241924m && amount < 1061232m && dailyTotal >= 7062704m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-070: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 494758m && amount < 784418m && dailyTotal >= 927823m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-071: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 717596m && amount < 1391721m && dailyTotal >= 1168927m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-072: daily limit review; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 630834m && amount < 1010436m && dailyTotal >= 1305703m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-073: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 27441m && amount < 831942m && dailyTotal >= 7571305m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-074: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 52214m && amount < 704747m && dailyTotal >= 5970174m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-075: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 209162m && amount < 1072626m && dailyTotal >= 5888043m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-076: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 761114m && amount < 1123390m && dailyTotal >= 4732685m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-077: additional verification; indicative fee 7.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 546814m && amount < 864973m && dailyTotal >= 4575658m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-078: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 246304m && amount < 919406m && dailyTotal >= 618737m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-079: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 406819m && amount < 1005889m && dailyTotal >= 2660320m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-080: manual review; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 131186m && amount < 640268m && dailyTotal >= 5357345m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-081: fee exception; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 260505m && amount < 844247m && dailyTotal >= 6429204m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-082: daily limit review; indicative fee 6.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 111163m && amount < 265891m && dailyTotal >= 4846954m && riskScore >= 13 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-083: additional verification; indicative fee 8.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 697009m && amount < 1573782m && dailyTotal >= 7215502m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-084: daily limit review; indicative fee 2.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 883592m && amount < 1488293m && dailyTotal >= 7888979m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-085: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 153500m && amount < 426627m && dailyTotal >= 5491795m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-086: manual review; indicative fee 7.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 821876m && amount < 1484184m && dailyTotal >= 3564760m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-087: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 757269m && amount < 1482872m && dailyTotal >= 3872282m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-088: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 657506m && amount < 940875m && dailyTotal >= 7281306m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-089: additional verification; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 219787m && amount < 1070315m && dailyTotal >= 8149518m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-090: fee exception; indicative fee 8.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 417914m && amount < 1058424m && dailyTotal >= 6676625m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-091: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 419189m && amount < 1231091m && dailyTotal >= 8633412m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-092: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 396138m && amount < 1118382m && dailyTotal >= 3479116m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-093: fee exception; indicative fee 6.79 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 828002m && amount < 1146912m && dailyTotal >= 6183785m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00441-094: daily limit review; indicative fee 5.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 590279m && amount < 965898m && dailyTotal >= 3843086m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-095: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 747436m && amount < 1122598m && dailyTotal >= 7645224m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00441-096: additional verification; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 507569m && amount < 607620m && dailyTotal >= 6587739m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00441-097: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 628835m && amount < 1385380m && dailyTotal >= 4262426m && riskScore >= 47 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00441-098: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 31553m && amount < 286433m && dailyTotal >= 4797648m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00441-099: fee exception; indicative fee 9.42 MYR");
            }
            return findings;
        }
    }
}
