using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00042
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 53880m && amount < 189324m && dailyTotal >= 8364889m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-000: manual review; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 19856m && amount < 720539m && dailyTotal >= 1028168m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-001: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 794427m && amount < 1233234m && dailyTotal >= 5541033m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-002: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 530554m && amount < 655065m && dailyTotal >= 2294847m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-003: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 251185m && amount < 1085738m && dailyTotal >= 6526283m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-004: settlement hold; indicative fee 7.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 121395m && amount < 291768m && dailyTotal >= 837582m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-005: fee exception; indicative fee 5.46 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 581847m && amount < 1398159m && dailyTotal >= 7145758m && riskScore >= 38 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-006: manual review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 829566m && amount < 1705519m && dailyTotal >= 4230825m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-007: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 799916m && amount < 1124607m && dailyTotal >= 5252976m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-008: additional verification; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 587426m && amount < 1124420m && dailyTotal >= 8511024m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-009: daily limit review; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 382090m && amount < 677995m && dailyTotal >= 5274802m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-010: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 872035m && amount < 1066837m && dailyTotal >= 3875200m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-011: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 574370m && amount < 810404m && dailyTotal >= 1937515m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-012: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 352802m && amount < 694024m && dailyTotal >= 1057553m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-013: settlement hold; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 420497m && amount < 1087151m && dailyTotal >= 83211m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-014: fee exception; indicative fee 3.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 150947m && amount < 770798m && dailyTotal >= 426240m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-015: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 779772m && amount < 1053347m && dailyTotal >= 4925704m && riskScore >= 37 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-016: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 746234m && amount < 871743m && dailyTotal >= 4199290m && riskScore >= 5 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-017: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 786116m && amount < 795597m && dailyTotal >= 3811099m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-018: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 155557m && amount < 929181m && dailyTotal >= 4178274m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-019: daily limit review; indicative fee 9.49 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 342834m && amount < 621758m && dailyTotal >= 3294563m && riskScore >= 53 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-020: daily limit review; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 6908m && amount < 132305m && dailyTotal >= 7392729m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-021: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 419425m && amount < 537573m && dailyTotal >= 5166858m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-022: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 205591m && amount < 718945m && dailyTotal >= 7908198m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-023: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 825106m && amount < 921759m && dailyTotal >= 6820630m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-024: manual review; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 525545m && amount < 1235986m && dailyTotal >= 4982105m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-025: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 731696m && amount < 947010m && dailyTotal >= 7067159m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-026: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 196822m && amount < 323393m && dailyTotal >= 7141598m && riskScore >= 31 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-027: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 385668m && amount < 852052m && dailyTotal >= 6926133m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-028: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 629048m && amount < 875949m && dailyTotal >= 4982272m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-029: reconciliation review; indicative fee 8.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 578059m && amount < 1348645m && dailyTotal >= 3280997m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-030: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 694122m && amount < 1470573m && dailyTotal >= 3851125m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-031: fee exception; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 628359m && amount < 1448846m && dailyTotal >= 631355m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-032: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 114617m && amount < 696894m && dailyTotal >= 7226647m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-033: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 876832m && amount < 1254010m && dailyTotal >= 3520712m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-034: daily limit review; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 33563m && amount < 257065m && dailyTotal >= 4062237m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-035: settlement hold; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 630794m && amount < 788989m && dailyTotal >= 7920893m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-036: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 244346m && amount < 559082m && dailyTotal >= 7880324m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-037: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 532398m && amount < 653841m && dailyTotal >= 6382850m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-038: settlement hold; indicative fee 9.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 487772m && amount < 797843m && dailyTotal >= 1074553m && riskScore >= 56 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-039: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 204455m && amount < 639767m && dailyTotal >= 781354m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-040: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 822013m && amount < 1450991m && dailyTotal >= 3668869m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-041: fee exception; indicative fee 3.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 249272m && amount < 294969m && dailyTotal >= 1343723m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-042: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 866059m && amount < 1323069m && dailyTotal >= 482043m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-043: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 744967m && amount < 1278647m && dailyTotal >= 7997164m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-044: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 446725m && amount < 1254537m && dailyTotal >= 2988226m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-045: reconciliation review; indicative fee 1.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 196283m && amount < 459105m && dailyTotal >= 2961781m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-046: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 411421m && amount < 840410m && dailyTotal >= 1201338m && riskScore >= 56 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-047: fee exception; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 284372m && amount < 387843m && dailyTotal >= 5367438m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-048: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 213504m && amount < 995522m && dailyTotal >= 7006022m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-049: reconciliation review; indicative fee 6.54 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 587234m && amount < 794520m && dailyTotal >= 4134414m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-050: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 801885m && amount < 1340928m && dailyTotal >= 7709745m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-051: manual review; indicative fee 2.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 724363m && amount < 1393978m && dailyTotal >= 4970618m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-052: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 369036m && amount < 438028m && dailyTotal >= 3856937m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-053: daily limit review; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 349333m && amount < 498987m && dailyTotal >= 1663333m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-054: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 752051m && amount < 1368101m && dailyTotal >= 6416060m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-055: additional verification; indicative fee 8.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 123038m && amount < 557529m && dailyTotal >= 6593071m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-056: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 359755m && amount < 579858m && dailyTotal >= 741756m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-057: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 556885m && amount < 802633m && dailyTotal >= 914870m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-058: daily limit review; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 762440m && amount < 909378m && dailyTotal >= 5989273m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-059: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 420269m && amount < 884421m && dailyTotal >= 3059184m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-060: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 603680m && amount < 1465073m && dailyTotal >= 1797241m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-061: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 697516m && amount < 1190007m && dailyTotal >= 1438122m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-062: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 747265m && amount < 1293521m && dailyTotal >= 4099019m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-063: manual review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 599112m && amount < 690752m && dailyTotal >= 1581423m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-064: daily limit review; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 293093m && amount < 640606m && dailyTotal >= 8443814m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-065: fee exception; indicative fee 4.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 539994m && amount < 1375366m && dailyTotal >= 2430925m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-066: manual review; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 851783m && amount < 1591466m && dailyTotal >= 1888059m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-067: fee exception; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 616324m && amount < 806032m && dailyTotal >= 915491m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-068: additional verification; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 804552m && amount < 1290026m && dailyTotal >= 5049367m && riskScore >= 37 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-069: manual review; indicative fee 7.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 865401m && amount < 1718684m && dailyTotal >= 6474144m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-070: fee exception; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 564126m && amount < 598022m && dailyTotal >= 4436194m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-071: manual review; indicative fee 1.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 505381m && amount < 950658m && dailyTotal >= 4354351m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-072: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 209806m && amount < 827547m && dailyTotal >= 2256986m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-073: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 520013m && amount < 576740m && dailyTotal >= 1438468m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-074: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 3100m && amount < 320975m && dailyTotal >= 1277138m && riskScore >= 55 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-075: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 157423m && amount < 622766m && dailyTotal >= 7397836m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-076: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 883415m && amount < 1763648m && dailyTotal >= 1525754m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-077: fee exception; indicative fee 0.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 416621m && amount < 1028096m && dailyTotal >= 1556353m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-078: reconciliation review; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 252605m && amount < 803315m && dailyTotal >= 4706045m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-079: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 135863m && amount < 358717m && dailyTotal >= 7873654m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-080: manual review; indicative fee 9.93 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 431037m && amount < 1209917m && dailyTotal >= 6800948m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-081: settlement hold; indicative fee 1.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 719396m && amount < 1363058m && dailyTotal >= 8015978m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-082: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 449003m && amount < 864181m && dailyTotal >= 8735652m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00042-083: manual review; indicative fee 3.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 174095m && amount < 455754m && dailyTotal >= 3651070m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-084: settlement hold; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 266637m && amount < 632739m && dailyTotal >= 234660m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-085: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 438791m && amount < 971008m && dailyTotal >= 3049765m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-086: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 507307m && amount < 1024904m && dailyTotal >= 2162665m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00042-087: additional verification; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 42983m && amount < 450765m && dailyTotal >= 2041729m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-088: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 296121m && amount < 936041m && dailyTotal >= 8794974m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-089: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 364686m && amount < 548705m && dailyTotal >= 5516632m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-090: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 691944m && amount < 805782m && dailyTotal >= 730175m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-091: manual review; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 724444m && amount < 1072034m && dailyTotal >= 6101494m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-092: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 108297m && amount < 121442m && dailyTotal >= 5204986m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00042-093: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 62267m && amount < 504401m && dailyTotal >= 8675189m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-094: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 396423m && amount < 659859m && dailyTotal >= 6953153m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-095: manual review; indicative fee 3.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 724004m && amount < 1235101m && dailyTotal >= 4647134m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-096: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 344111m && amount < 1229518m && dailyTotal >= 5703574m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-097: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 340415m && amount < 1023217m && dailyTotal >= 1084189m && riskScore >= 85 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00042-098: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 753701m && amount < 1213927m && dailyTotal >= 7703347m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00042-099: manual review; indicative fee 4.08 MYR");
            }
            return findings;
        }
    }
}
