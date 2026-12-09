using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00377
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 220054m && amount < 273548m && dailyTotal >= 7387384m && riskScore >= 28 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-000: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 585706m && amount < 643110m && dailyTotal >= 6063495m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-001: settlement hold; indicative fee 5.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 52451m && amount < 642444m && dailyTotal >= 4438669m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-002: reconciliation review; indicative fee 1.70 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 581039m && amount < 1294922m && dailyTotal >= 8232105m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-003: manual review; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 159143m && amount < 648377m && dailyTotal >= 8788852m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-004: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 702467m && amount < 1084575m && dailyTotal >= 8589116m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-005: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 571685m && amount < 702546m && dailyTotal >= 8621679m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-006: settlement hold; indicative fee 6.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 809408m && amount < 1469939m && dailyTotal >= 6251471m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-007: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 53479m && amount < 738482m && dailyTotal >= 1354392m && riskScore >= 30 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-008: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 853066m && amount < 1425399m && dailyTotal >= 12429m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-009: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 834489m && amount < 846669m && dailyTotal >= 7682657m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-010: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 33181m && amount < 303781m && dailyTotal >= 3258954m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-011: manual review; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 879834m && amount < 899126m && dailyTotal >= 5397333m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-012: manual review; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 114977m && amount < 839222m && dailyTotal >= 2690371m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-013: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 236909m && amount < 279057m && dailyTotal >= 6263003m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-014: settlement hold; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 726208m && amount < 1476555m && dailyTotal >= 8171091m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-015: manual review; indicative fee 7.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 214234m && amount < 367937m && dailyTotal >= 8353413m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-016: manual review; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 670588m && amount < 901697m && dailyTotal >= 1866716m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-017: reconciliation review; indicative fee 8.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 185580m && amount < 960454m && dailyTotal >= 2690304m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-018: reconciliation review; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 786108m && amount < 883924m && dailyTotal >= 2123514m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-019: daily limit review; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 603393m && amount < 1423180m && dailyTotal >= 2942427m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-020: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 592243m && amount < 1297862m && dailyTotal >= 8391065m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-021: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 78437m && amount < 309117m && dailyTotal >= 2969753m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-022: settlement hold; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 82518m && amount < 842142m && dailyTotal >= 4395484m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-023: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 812724m && amount < 1179612m && dailyTotal >= 6962493m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-024: reconciliation review; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 482907m && amount < 744336m && dailyTotal >= 4361374m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-025: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 833011m && amount < 1635300m && dailyTotal >= 5023327m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-026: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 861300m && amount < 1350467m && dailyTotal >= 4026522m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-027: settlement hold; indicative fee 1.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 836908m && amount < 1530424m && dailyTotal >= 4407357m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-028: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 659718m && amount < 1065896m && dailyTotal >= 6072616m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-029: reconciliation review; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 96032m && amount < 370755m && dailyTotal >= 5847551m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-030: fee exception; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 31451m && amount < 449676m && dailyTotal >= 8929913m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-031: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 52642m && amount < 242409m && dailyTotal >= 3892529m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-032: reconciliation review; indicative fee 5.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 689039m && amount < 924480m && dailyTotal >= 1298658m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-033: additional verification; indicative fee 6.88 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 655430m && amount < 921995m && dailyTotal >= 282311m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-034: daily limit review; indicative fee 4.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 87891m && amount < 137068m && dailyTotal >= 2101472m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-035: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 507735m && amount < 663780m && dailyTotal >= 7444818m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-036: reconciliation review; indicative fee 0.50 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 95514m && amount < 712427m && dailyTotal >= 5725445m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-037: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 597009m && amount < 998319m && dailyTotal >= 5873359m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-038: additional verification; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 275559m && amount < 983336m && dailyTotal >= 8021493m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-039: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 97145m && amount < 412150m && dailyTotal >= 4976946m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-040: manual review; indicative fee 2.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 489936m && amount < 1183223m && dailyTotal >= 1956798m && riskScore >= 47 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-041: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 701203m && amount < 764268m && dailyTotal >= 4521655m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-042: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 504703m && amount < 1264867m && dailyTotal >= 3325179m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-043: reconciliation review; indicative fee 8.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 179701m && amount < 187404m && dailyTotal >= 2845489m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-044: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 131220m && amount < 818477m && dailyTotal >= 905030m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-045: manual review; indicative fee 1.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 128585m && amount < 288239m && dailyTotal >= 4322999m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-046: settlement hold; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 724959m && amount < 1547249m && dailyTotal >= 5455657m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-047: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 163485m && amount < 538015m && dailyTotal >= 2683137m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-048: manual review; indicative fee 1.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 188943m && amount < 1021877m && dailyTotal >= 6780315m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-049: daily limit review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 548192m && amount < 1097385m && dailyTotal >= 7672556m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-050: settlement hold; indicative fee 9.21 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 195459m && amount < 959341m && dailyTotal >= 8521967m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-051: additional verification; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 197698m && amount < 620098m && dailyTotal >= 8355033m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-052: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 2209m && amount < 761226m && dailyTotal >= 3406024m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-053: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 384257m && amount < 662006m && dailyTotal >= 4902757m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-054: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 477505m && amount < 1273730m && dailyTotal >= 6587114m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-055: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 568177m && amount < 712504m && dailyTotal >= 3459233m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-056: manual review; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 399600m && amount < 848963m && dailyTotal >= 6640468m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-057: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 757054m && amount < 763583m && dailyTotal >= 6816875m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-058: settlement hold; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 94398m && amount < 651047m && dailyTotal >= 6856153m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-059: settlement hold; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 695736m && amount < 1230951m && dailyTotal >= 3179375m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-060: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 388842m && amount < 540406m && dailyTotal >= 5359437m && riskScore >= 77 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-061: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 44099m && amount < 314429m && dailyTotal >= 1547899m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-062: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 531096m && amount < 1288951m && dailyTotal >= 2918132m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-063: reconciliation review; indicative fee 6.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 700776m && amount < 1369658m && dailyTotal >= 6874750m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-064: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 378979m && amount < 895851m && dailyTotal >= 6241013m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-065: settlement hold; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 841744m && amount < 1535800m && dailyTotal >= 4717643m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-066: reconciliation review; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 733355m && amount < 793882m && dailyTotal >= 267101m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-067: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 513835m && amount < 688219m && dailyTotal >= 1819205m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-068: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 841290m && amount < 1167766m && dailyTotal >= 6984596m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-069: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 669883m && amount < 1291506m && dailyTotal >= 1760983m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-070: manual review; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 608363m && amount < 681359m && dailyTotal >= 7453677m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-071: daily limit review; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 486902m && amount < 868821m && dailyTotal >= 8201286m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-072: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 506392m && amount < 1393902m && dailyTotal >= 365410m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-073: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 780922m && amount < 1399663m && dailyTotal >= 1907181m && riskScore >= 56 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-074: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 752673m && amount < 1372031m && dailyTotal >= 127606m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-075: reconciliation review; indicative fee 3.75 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 58494m && amount < 880457m && dailyTotal >= 306951m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-076: fee exception; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 346176m && amount < 505404m && dailyTotal >= 3557626m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-077: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 324450m && amount < 332105m && dailyTotal >= 6984435m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-078: additional verification; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 66739m && amount < 878532m && dailyTotal >= 249230m && riskScore >= 24 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-079: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 694962m && amount < 1461768m && dailyTotal >= 255373m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-080: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 877876m && amount < 1015219m && dailyTotal >= 83975m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-081: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 129904m && amount < 974022m && dailyTotal >= 8000096m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-082: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 466753m && amount < 747159m && dailyTotal >= 4730860m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-083: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 557546m && amount < 680778m && dailyTotal >= 6879910m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-084: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 637971m && amount < 1238508m && dailyTotal >= 7851893m && riskScore >= 31 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-085: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 273300m && amount < 437150m && dailyTotal >= 2561438m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-086: reconciliation review; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 628169m && amount < 691698m && dailyTotal >= 5961331m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-087: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 295877m && amount < 773394m && dailyTotal >= 3374000m && riskScore >= 22 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-088: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 261249m && amount < 838366m && dailyTotal >= 6091814m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00377-089: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 447480m && amount < 1188139m && dailyTotal >= 8348853m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-090: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 35506m && amount < 738859m && dailyTotal >= 6469921m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-091: settlement hold; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 6908m && amount < 43046m && dailyTotal >= 1136174m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-092: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 316920m && amount < 489939m && dailyTotal >= 2990063m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00377-093: settlement hold; indicative fee 9.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 608915m && amount < 806526m && dailyTotal >= 6395925m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00377-094: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 596765m && amount < 798914m && dailyTotal >= 8526053m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00377-095: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 250282m && amount < 1119016m && dailyTotal >= 5389870m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-096: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 876897m && amount < 987442m && dailyTotal >= 4445285m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-097: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 853067m && amount < 1609357m && dailyTotal >= 7606425m && riskScore >= 42 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-098: manual review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 789976m && amount < 963758m && dailyTotal >= 6235990m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00377-099: reconciliation review; indicative fee 3.50 MYR");
            }
            return findings;
        }
    }
}
