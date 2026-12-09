using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00510
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 596460m && amount < 875287m && dailyTotal >= 6197861m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-000: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 181106m && amount < 503975m && dailyTotal >= 717008m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-001: additional verification; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 115200m && amount < 705840m && dailyTotal >= 5600610m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-002: additional verification; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 109791m && amount < 175657m && dailyTotal >= 7739740m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-003: manual review; indicative fee 4.75 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 20705m && amount < 735081m && dailyTotal >= 7448723m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-004: settlement hold; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 109637m && amount < 674321m && dailyTotal >= 6545710m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-005: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 222826m && amount < 819857m && dailyTotal >= 3216788m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-006: daily limit review; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 523421m && amount < 1129246m && dailyTotal >= 2937882m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-007: daily limit review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 631778m && amount < 1442571m && dailyTotal >= 5027250m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-008: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 447185m && amount < 1209855m && dailyTotal >= 1300010m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-009: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 245619m && amount < 565529m && dailyTotal >= 2332851m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-010: daily limit review; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 79094m && amount < 639828m && dailyTotal >= 7559843m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-011: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 446700m && amount < 1095087m && dailyTotal >= 121653m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-012: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 201699m && amount < 347374m && dailyTotal >= 2048712m && riskScore >= 47 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-013: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 424814m && amount < 1050132m && dailyTotal >= 8567463m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-014: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 492808m && amount < 1170021m && dailyTotal >= 2485344m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-015: settlement hold; indicative fee 4.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 505912m && amount < 742876m && dailyTotal >= 3764914m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-016: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 703135m && amount < 1281583m && dailyTotal >= 2068460m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-017: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 672152m && amount < 1158507m && dailyTotal >= 8958198m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-018: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 834678m && amount < 867163m && dailyTotal >= 307073m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-019: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 324860m && amount < 679494m && dailyTotal >= 6152349m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-020: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 588012m && amount < 824424m && dailyTotal >= 1020898m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-021: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 425400m && amount < 614507m && dailyTotal >= 5010067m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-022: daily limit review; indicative fee 4.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 681993m && amount < 1333583m && dailyTotal >= 8395531m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-023: daily limit review; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 742799m && amount < 1217726m && dailyTotal >= 4269946m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-024: reconciliation review; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 567502m && amount < 660088m && dailyTotal >= 5258341m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-025: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 405790m && amount < 944027m && dailyTotal >= 1500737m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-026: manual review; indicative fee 6.81 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 53238m && amount < 684241m && dailyTotal >= 269718m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-027: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 685045m && amount < 1015860m && dailyTotal >= 6828667m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-028: fee exception; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 412867m && amount < 510601m && dailyTotal >= 5664798m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-029: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 228387m && amount < 374265m && dailyTotal >= 7076109m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-030: daily limit review; indicative fee 5.02 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 201829m && amount < 957978m && dailyTotal >= 5133991m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-031: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 239361m && amount < 982417m && dailyTotal >= 6880485m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-032: fee exception; indicative fee 8.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 718637m && amount < 1305186m && dailyTotal >= 2013759m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-033: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 678875m && amount < 1405472m && dailyTotal >= 4986634m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-034: additional verification; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 615700m && amount < 1151049m && dailyTotal >= 5795933m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-035: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 363499m && amount < 570679m && dailyTotal >= 1018776m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-036: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 208529m && amount < 291436m && dailyTotal >= 4935024m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-037: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 301263m && amount < 313722m && dailyTotal >= 6074552m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-038: settlement hold; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 185512m && amount < 920341m && dailyTotal >= 6044263m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-039: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 694291m && amount < 1297950m && dailyTotal >= 876346m && riskScore >= 20 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-040: settlement hold; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 355230m && amount < 679601m && dailyTotal >= 8149687m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-041: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 172193m && amount < 1035130m && dailyTotal >= 2865475m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-042: manual review; indicative fee 2.38 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 290047m && amount < 849741m && dailyTotal >= 2875398m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-043: additional verification; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 573325m && amount < 1108600m && dailyTotal >= 58308m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-044: settlement hold; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 22256m && amount < 822372m && dailyTotal >= 5655004m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-045: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 300151m && amount < 902651m && dailyTotal >= 1187445m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-046: additional verification; indicative fee 5.31 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 519847m && amount < 565003m && dailyTotal >= 7141125m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-047: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 163842m && amount < 577075m && dailyTotal >= 1604046m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-048: manual review; indicative fee 0.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 340136m && amount < 495163m && dailyTotal >= 3691862m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-049: reconciliation review; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 814806m && amount < 820239m && dailyTotal >= 957315m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-050: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 84215m && amount < 982168m && dailyTotal >= 6635948m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-051: reconciliation review; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 22451m && amount < 528075m && dailyTotal >= 2814570m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-052: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 343746m && amount < 864134m && dailyTotal >= 7692858m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-053: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 805249m && amount < 1410492m && dailyTotal >= 5834710m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-054: additional verification; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 231175m && amount < 894441m && dailyTotal >= 3306740m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-055: manual review; indicative fee 8.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 173043m && amount < 270739m && dailyTotal >= 5784881m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-056: fee exception; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 450520m && amount < 646031m && dailyTotal >= 755111m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-057: manual review; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 842617m && amount < 980165m && dailyTotal >= 3995704m && riskScore >= 62 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-058: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 711037m && amount < 1222798m && dailyTotal >= 8354688m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-059: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 164257m && amount < 185442m && dailyTotal >= 2782828m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-060: additional verification; indicative fee 0.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 20028m && amount < 608758m && dailyTotal >= 2570330m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-061: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 679999m && amount < 1401698m && dailyTotal >= 5803062m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-062: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 850178m && amount < 1607792m && dailyTotal >= 4730602m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-063: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 587098m && amount < 1331188m && dailyTotal >= 150446m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-064: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 235463m && amount < 862372m && dailyTotal >= 7729568m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-065: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 118545m && amount < 733916m && dailyTotal >= 1218718m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-066: settlement hold; indicative fee 5.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 698365m && amount < 1288018m && dailyTotal >= 6305131m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-067: daily limit review; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 112049m && amount < 602121m && dailyTotal >= 320263m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-068: fee exception; indicative fee 1.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 219337m && amount < 844501m && dailyTotal >= 171668m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-069: fee exception; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 771057m && amount < 866235m && dailyTotal >= 8183001m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-070: fee exception; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 677382m && amount < 1505254m && dailyTotal >= 5877926m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-071: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 886356m && amount < 1054086m && dailyTotal >= 997489m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-072: reconciliation review; indicative fee 3.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 847334m && amount < 1249331m && dailyTotal >= 4064596m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-073: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 669668m && amount < 799394m && dailyTotal >= 2252289m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-074: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 791276m && amount < 1488710m && dailyTotal >= 2295563m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-075: manual review; indicative fee 1.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 469284m && amount < 793315m && dailyTotal >= 1090481m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-076: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 302715m && amount < 524992m && dailyTotal >= 4653407m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-077: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 504274m && amount < 928888m && dailyTotal >= 156235m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-078: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 444351m && amount < 609676m && dailyTotal >= 1590878m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-079: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 8146m && amount < 38475m && dailyTotal >= 6158521m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-080: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 400891m && amount < 1020319m && dailyTotal >= 3083827m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-081: fee exception; indicative fee 1.93 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 663339m && amount < 975121m && dailyTotal >= 8080882m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-082: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 355444m && amount < 1086757m && dailyTotal >= 6918677m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-083: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 112086m && amount < 539386m && dailyTotal >= 1753572m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-084: fee exception; indicative fee 0.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 266206m && amount < 292995m && dailyTotal >= 5647444m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-085: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 762833m && amount < 844572m && dailyTotal >= 8876413m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00510-086: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 241013m && amount < 875432m && dailyTotal >= 7922703m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-087: fee exception; indicative fee 9.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 267347m && amount < 848836m && dailyTotal >= 6811581m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-088: fee exception; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 271573m && amount < 621945m && dailyTotal >= 2289247m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-089: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 696536m && amount < 1428339m && dailyTotal >= 4763043m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-090: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 866661m && amount < 997937m && dailyTotal >= 2247767m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-091: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 148732m && amount < 220921m && dailyTotal >= 1081457m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-092: manual review; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 242423m && amount < 781545m && dailyTotal >= 7968376m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-093: additional verification; indicative fee 5.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 169554m && amount < 723663m && dailyTotal >= 1813135m && riskScore >= 96 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-094: reconciliation review; indicative fee 9.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 848178m && amount < 1732060m && dailyTotal >= 2753160m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00510-095: settlement hold; indicative fee 7.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 208266m && amount < 313240m && dailyTotal >= 3791910m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-096: daily limit review; indicative fee 5.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 657381m && amount < 1447156m && dailyTotal >= 4809815m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00510-097: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 627703m && amount < 1369960m && dailyTotal >= 8681190m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00510-098: daily limit review; indicative fee 2.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 451340m && amount < 471846m && dailyTotal >= 4547276m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00510-099: fee exception; indicative fee 3.92 MYR");
            }
            return findings;
        }
    }
}
