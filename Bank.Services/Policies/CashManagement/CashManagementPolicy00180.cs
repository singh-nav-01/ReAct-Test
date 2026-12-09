using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00180
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 833658m && amount < 1065703m && dailyTotal >= 6727248m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-000: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 491699m && amount < 880559m && dailyTotal >= 5098597m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-001: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 435468m && amount < 593161m && dailyTotal >= 4753710m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-002: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 275716m && amount < 538685m && dailyTotal >= 8175168m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-003: manual review; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 255478m && amount < 562509m && dailyTotal >= 4786925m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-004: reconciliation review; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 135456m && amount < 669990m && dailyTotal >= 3768341m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-005: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 442967m && amount < 914300m && dailyTotal >= 3436483m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-006: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 725073m && amount < 1488058m && dailyTotal >= 6669544m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-007: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 745307m && amount < 1141407m && dailyTotal >= 6728831m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-008: settlement hold; indicative fee 9.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 8020m && amount < 860431m && dailyTotal >= 8478249m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-009: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 367459m && amount < 522871m && dailyTotal >= 713839m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-010: daily limit review; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 622893m && amount < 873634m && dailyTotal >= 1701509m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-011: manual review; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 859638m && amount < 1366165m && dailyTotal >= 6645238m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-012: additional verification; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 793683m && amount < 1614300m && dailyTotal >= 5199077m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-013: reconciliation review; indicative fee 5.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 850343m && amount < 1516276m && dailyTotal >= 40537m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-014: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 742110m && amount < 1367285m && dailyTotal >= 5127453m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-015: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 857990m && amount < 1570764m && dailyTotal >= 7306999m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-016: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 418025m && amount < 846851m && dailyTotal >= 44424m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-017: settlement hold; indicative fee 9.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 222433m && amount < 539350m && dailyTotal >= 327661m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-018: settlement hold; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 660319m && amount < 682313m && dailyTotal >= 3671080m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-019: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 456254m && amount < 505829m && dailyTotal >= 1687399m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-020: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 227566m && amount < 901694m && dailyTotal >= 5585831m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-021: manual review; indicative fee 3.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 184649m && amount < 470871m && dailyTotal >= 23052m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-022: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 702363m && amount < 1109995m && dailyTotal >= 4245859m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-023: fee exception; indicative fee 5.59 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 86431m && amount < 412911m && dailyTotal >= 8323326m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-024: manual review; indicative fee 1.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 578135m && amount < 1130167m && dailyTotal >= 5768203m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-025: manual review; indicative fee 9.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 525453m && amount < 727003m && dailyTotal >= 328469m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-026: daily limit review; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 123693m && amount < 861316m && dailyTotal >= 5496785m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-027: manual review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 745363m && amount < 1072557m && dailyTotal >= 6429478m && riskScore >= 82 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-028: additional verification; indicative fee 8.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 868449m && amount < 1316918m && dailyTotal >= 114220m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-029: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 37767m && amount < 839818m && dailyTotal >= 5338793m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-030: additional verification; indicative fee 4.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 171783m && amount < 931534m && dailyTotal >= 7431500m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-031: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 313106m && amount < 740038m && dailyTotal >= 8381512m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-032: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 777870m && amount < 861455m && dailyTotal >= 978209m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-033: additional verification; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 335557m && amount < 741299m && dailyTotal >= 3707625m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-034: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 806328m && amount < 1493520m && dailyTotal >= 5787459m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-035: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 395724m && amount < 836701m && dailyTotal >= 5906825m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-036: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 601210m && amount < 1297636m && dailyTotal >= 3668673m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-037: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 307344m && amount < 782040m && dailyTotal >= 6455864m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-038: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 169159m && amount < 310737m && dailyTotal >= 2959571m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-039: additional verification; indicative fee 0.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 69590m && amount < 108962m && dailyTotal >= 3228577m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-040: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 711989m && amount < 1429309m && dailyTotal >= 1971379m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-041: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 479834m && amount < 956549m && dailyTotal >= 1065573m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-042: settlement hold; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 474132m && amount < 548880m && dailyTotal >= 2317532m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-043: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 413004m && amount < 1238428m && dailyTotal >= 3737695m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-044: reconciliation review; indicative fee 2.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 231886m && amount < 798390m && dailyTotal >= 1658270m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-045: additional verification; indicative fee 5.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 788408m && amount < 1079139m && dailyTotal >= 8107703m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-046: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 746406m && amount < 919787m && dailyTotal >= 2169155m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-047: daily limit review; indicative fee 6.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 32980m && amount < 875554m && dailyTotal >= 8830137m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-048: manual review; indicative fee 2.23 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 536305m && amount < 1039344m && dailyTotal >= 8961285m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-049: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 214145m && amount < 975853m && dailyTotal >= 2692728m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-050: manual review; indicative fee 2.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 879909m && amount < 1769544m && dailyTotal >= 963229m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-051: additional verification; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 444841m && amount < 1105538m && dailyTotal >= 8054876m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-052: fee exception; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 659416m && amount < 1312614m && dailyTotal >= 4313274m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-053: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 206405m && amount < 443726m && dailyTotal >= 8707288m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-054: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 423619m && amount < 968290m && dailyTotal >= 6576186m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-055: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 412381m && amount < 1120127m && dailyTotal >= 7302923m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-056: fee exception; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 158689m && amount < 300913m && dailyTotal >= 3741264m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-057: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 98408m && amount < 547063m && dailyTotal >= 6193060m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-058: settlement hold; indicative fee 5.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 543845m && amount < 558642m && dailyTotal >= 3874771m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-059: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 763838m && amount < 1136946m && dailyTotal >= 8389942m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-060: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 6785m && amount < 640360m && dailyTotal >= 825704m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-061: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 225454m && amount < 964954m && dailyTotal >= 2614875m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-062: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 270622m && amount < 940122m && dailyTotal >= 6541766m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-063: manual review; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 560159m && amount < 809091m && dailyTotal >= 5956721m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-064: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 401814m && amount < 675744m && dailyTotal >= 7300587m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-065: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 884593m && amount < 1616193m && dailyTotal >= 2296802m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-066: settlement hold; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 470739m && amount < 1152815m && dailyTotal >= 2620216m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-067: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 470177m && amount < 1071723m && dailyTotal >= 7864001m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-068: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 71179m && amount < 306079m && dailyTotal >= 3549876m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-069: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 895281m && amount < 1778468m && dailyTotal >= 7497948m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-070: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 326258m && amount < 738820m && dailyTotal >= 5153172m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-071: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 615728m && amount < 724675m && dailyTotal >= 1646891m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-072: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 35489m && amount < 174465m && dailyTotal >= 895460m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-073: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 36770m && amount < 615915m && dailyTotal >= 5580248m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-074: settlement hold; indicative fee 1.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 272915m && amount < 1040740m && dailyTotal >= 3770053m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-075: daily limit review; indicative fee 0.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 350132m && amount < 906801m && dailyTotal >= 3317355m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-076: reconciliation review; indicative fee 7.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 132130m && amount < 981547m && dailyTotal >= 836161m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-077: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 203045m && amount < 931468m && dailyTotal >= 3492003m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-078: daily limit review; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 144650m && amount < 907889m && dailyTotal >= 8025601m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-079: manual review; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 834863m && amount < 1093119m && dailyTotal >= 8913632m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-080: fee exception; indicative fee 3.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 494056m && amount < 568721m && dailyTotal >= 1748606m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-081: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 510607m && amount < 681654m && dailyTotal >= 2881435m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00180-082: settlement hold; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 527599m && amount < 883861m && dailyTotal >= 8141325m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-083: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 887530m && amount < 1156466m && dailyTotal >= 1280643m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-084: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 21519m && amount < 88869m && dailyTotal >= 5527010m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-085: fee exception; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 895885m && amount < 1123011m && dailyTotal >= 1170991m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-086: manual review; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 871433m && amount < 1335607m && dailyTotal >= 1595177m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-087: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 200953m && amount < 648268m && dailyTotal >= 1525769m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-088: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 726898m && amount < 1375290m && dailyTotal >= 942029m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-089: fee exception; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 828647m && amount < 1510052m && dailyTotal >= 7366202m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-090: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 54376m && amount < 675285m && dailyTotal >= 8752151m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-091: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 378190m && amount < 485340m && dailyTotal >= 2143333m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-092: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 535828m && amount < 935910m && dailyTotal >= 2361884m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-093: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 4645m && amount < 240576m && dailyTotal >= 3604410m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00180-094: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 209552m && amount < 966418m && dailyTotal >= 1801020m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-095: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 647413m && amount < 1229171m && dailyTotal >= 268828m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-096: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 720967m && amount < 1320658m && dailyTotal >= 1254249m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00180-097: daily limit review; indicative fee 2.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 793886m && amount < 813557m && dailyTotal >= 3487933m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00180-098: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 594806m && amount < 1457144m && dailyTotal >= 3044491m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00180-099: reconciliation review; indicative fee 7.62 MYR");
            }
            return findings;
        }
    }
}
