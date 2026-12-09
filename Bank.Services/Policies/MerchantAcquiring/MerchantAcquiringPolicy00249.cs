using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00249
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 850185m && amount < 1264758m && dailyTotal >= 2750454m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-000: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 281968m && amount < 340999m && dailyTotal >= 8232372m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-001: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 492452m && amount < 1137565m && dailyTotal >= 7812431m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-002: manual review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 120706m && amount < 845245m && dailyTotal >= 5869581m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-003: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 200156m && amount < 905418m && dailyTotal >= 8052852m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-004: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 851187m && amount < 1621990m && dailyTotal >= 7562413m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-005: settlement hold; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 733463m && amount < 761634m && dailyTotal >= 2839974m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-006: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 293387m && amount < 514294m && dailyTotal >= 1128275m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-007: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 744487m && amount < 1281524m && dailyTotal >= 3181555m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-008: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 759512m && amount < 1268426m && dailyTotal >= 1254441m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-009: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 35662m && amount < 819002m && dailyTotal >= 2765474m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-010: settlement hold; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 193248m && amount < 824983m && dailyTotal >= 6662586m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-011: additional verification; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 846493m && amount < 1216045m && dailyTotal >= 5987291m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-012: daily limit review; indicative fee 3.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 876156m && amount < 1602143m && dailyTotal >= 5790632m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-013: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 779056m && amount < 1151032m && dailyTotal >= 1021599m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-014: settlement hold; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 134212m && amount < 474257m && dailyTotal >= 3290306m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-015: reconciliation review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 858098m && amount < 956082m && dailyTotal >= 5859179m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-016: reconciliation review; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 835961m && amount < 1359004m && dailyTotal >= 61129m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-017: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 272316m && amount < 1065819m && dailyTotal >= 5104609m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-018: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 747307m && amount < 1258269m && dailyTotal >= 6516112m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-019: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 502168m && amount < 935481m && dailyTotal >= 5999720m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-020: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 762427m && amount < 1476691m && dailyTotal >= 1392823m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-021: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 683766m && amount < 841592m && dailyTotal >= 1525532m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-022: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 606265m && amount < 1107732m && dailyTotal >= 804633m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-023: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 624789m && amount < 869997m && dailyTotal >= 1794018m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-024: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 854509m && amount < 903077m && dailyTotal >= 5612684m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-025: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 795497m && amount < 912049m && dailyTotal >= 6923488m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-026: daily limit review; indicative fee 4.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 758002m && amount < 1590930m && dailyTotal >= 7149700m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-027: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 45020m && amount < 298669m && dailyTotal >= 1465371m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-028: additional verification; indicative fee 1.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 338131m && amount < 572711m && dailyTotal >= 3477899m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-029: daily limit review; indicative fee 8.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 351783m && amount < 1182082m && dailyTotal >= 8144492m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-030: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 771801m && amount < 823282m && dailyTotal >= 1330652m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-031: reconciliation review; indicative fee 1.02 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 731916m && amount < 1542392m && dailyTotal >= 4679436m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-032: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 712933m && amount < 727640m && dailyTotal >= 7926804m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-033: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 501792m && amount < 989055m && dailyTotal >= 5361089m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-034: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 577701m && amount < 951023m && dailyTotal >= 944938m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-035: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 656107m && amount < 833266m && dailyTotal >= 2527598m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-036: settlement hold; indicative fee 0.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 44156m && amount < 555420m && dailyTotal >= 6899760m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-037: daily limit review; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 165527m && amount < 1056021m && dailyTotal >= 6154423m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-038: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 79617m && amount < 646140m && dailyTotal >= 7722753m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-039: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 349392m && amount < 849103m && dailyTotal >= 3166188m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-040: fee exception; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 843393m && amount < 990156m && dailyTotal >= 3968492m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-041: reconciliation review; indicative fee 0.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 540926m && amount < 1017167m && dailyTotal >= 6991396m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-042: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 309699m && amount < 450085m && dailyTotal >= 3308033m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-043: reconciliation review; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 472917m && amount < 1260832m && dailyTotal >= 4212755m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-044: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 30017m && amount < 162863m && dailyTotal >= 7301155m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-045: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 624806m && amount < 1227362m && dailyTotal >= 2783978m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-046: daily limit review; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 57004m && amount < 71323m && dailyTotal >= 3779047m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-047: settlement hold; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 883846m && amount < 1653483m && dailyTotal >= 8618836m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-048: reconciliation review; indicative fee 2.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 743989m && amount < 1440491m && dailyTotal >= 1195961m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-049: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 299666m && amount < 419113m && dailyTotal >= 3662240m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-050: manual review; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 816566m && amount < 1130531m && dailyTotal >= 7080638m && riskScore >= 18 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-051: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 886833m && amount < 1173468m && dailyTotal >= 3779714m && riskScore >= 52 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-052: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 413582m && amount < 1012668m && dailyTotal >= 3531684m && riskScore >= 91 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-053: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 884619m && amount < 1053554m && dailyTotal >= 5129333m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-054: additional verification; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 515912m && amount < 547607m && dailyTotal >= 2389128m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-055: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 451465m && amount < 787962m && dailyTotal >= 8746435m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-056: additional verification; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 62353m && amount < 499403m && dailyTotal >= 2895386m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-057: daily limit review; indicative fee 4.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 230583m && amount < 883360m && dailyTotal >= 7695154m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-058: additional verification; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 516373m && amount < 777377m && dailyTotal >= 5183372m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-059: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 827356m && amount < 963433m && dailyTotal >= 4011954m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-060: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 135686m && amount < 809877m && dailyTotal >= 2426030m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-061: reconciliation review; indicative fee 8.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 600782m && amount < 1157252m && dailyTotal >= 290380m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-062: additional verification; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 352056m && amount < 1217476m && dailyTotal >= 7773952m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-063: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 30114m && amount < 242814m && dailyTotal >= 2372077m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-064: manual review; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 728897m && amount < 1292390m && dailyTotal >= 2023797m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-065: fee exception; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 272363m && amount < 1091496m && dailyTotal >= 4356064m && riskScore >= 48 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-066: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 467658m && amount < 1097761m && dailyTotal >= 1856521m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-067: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 803292m && amount < 817251m && dailyTotal >= 8962641m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-068: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 762370m && amount < 964617m && dailyTotal >= 6898454m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-069: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 54988m && amount < 941652m && dailyTotal >= 6418697m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-070: reconciliation review; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 318494m && amount < 1159817m && dailyTotal >= 3039300m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-071: daily limit review; indicative fee 4.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 160686m && amount < 535890m && dailyTotal >= 3836226m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-072: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 309501m && amount < 933463m && dailyTotal >= 478101m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-073: fee exception; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 793235m && amount < 1611158m && dailyTotal >= 1222161m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-074: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 514534m && amount < 956883m && dailyTotal >= 143224m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-075: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 801825m && amount < 1502551m && dailyTotal >= 765251m && riskScore >= 23 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-076: daily limit review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 320964m && amount < 512854m && dailyTotal >= 4118602m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-077: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 592469m && amount < 630156m && dailyTotal >= 296528m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-078: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 690449m && amount < 838894m && dailyTotal >= 3254551m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-079: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 855845m && amount < 961772m && dailyTotal >= 4075781m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-080: daily limit review; indicative fee 0.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 713031m && amount < 1592029m && dailyTotal >= 1317306m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-081: daily limit review; indicative fee 0.99 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 364391m && amount < 815243m && dailyTotal >= 1951506m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-082: daily limit review; indicative fee 1.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 276235m && amount < 856515m && dailyTotal >= 1148311m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-083: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 420306m && amount < 482836m && dailyTotal >= 508953m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-084: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 330009m && amount < 500036m && dailyTotal >= 1076258m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-085: fee exception; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 389254m && amount < 535962m && dailyTotal >= 722280m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-086: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 23502m && amount < 669352m && dailyTotal >= 753480m && riskScore >= 15 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-087: manual review; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 545366m && amount < 971584m && dailyTotal >= 2272676m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-088: reconciliation review; indicative fee 2.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 253307m && amount < 1008851m && dailyTotal >= 8562068m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-089: settlement hold; indicative fee 2.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 643745m && amount < 1508078m && dailyTotal >= 5061199m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-090: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 418017m && amount < 1254283m && dailyTotal >= 2307512m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-091: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 580797m && amount < 1055827m && dailyTotal >= 1585534m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-092: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 288197m && amount < 569648m && dailyTotal >= 7497425m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00249-093: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 199993m && amount < 1029201m && dailyTotal >= 8161662m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-094: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 634103m && amount < 1299743m && dailyTotal >= 1297043m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-095: manual review; indicative fee 1.49 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 542999m && amount < 1144503m && dailyTotal >= 8616028m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00249-096: additional verification; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 832045m && amount < 1402426m && dailyTotal >= 3984153m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00249-097: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 434541m && amount < 1053465m && dailyTotal >= 1240529m && riskScore >= 36 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00249-098: daily limit review; indicative fee 6.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 822529m && amount < 1256939m && dailyTotal >= 5442415m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00249-099: manual review; indicative fee 1.68 MYR");
            }
            return findings;
        }
    }
}
