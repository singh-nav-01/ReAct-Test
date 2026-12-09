using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00306
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 225329m && amount < 953063m && dailyTotal >= 4865310m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-000: fee exception; indicative fee 1.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 59993m && amount < 361438m && dailyTotal >= 8088102m && riskScore >= 4 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-001: additional verification; indicative fee 2.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 131727m && amount < 1006520m && dailyTotal >= 1074272m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-002: daily limit review; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 537956m && amount < 566265m && dailyTotal >= 3034034m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-003: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 182779m && amount < 547008m && dailyTotal >= 3914398m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-004: daily limit review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 307905m && amount < 1000841m && dailyTotal >= 6129467m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-005: reconciliation review; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 711760m && amount < 919007m && dailyTotal >= 7185598m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-006: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 653343m && amount < 865880m && dailyTotal >= 2442214m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-007: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 234302m && amount < 1000429m && dailyTotal >= 4327353m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-008: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 227017m && amount < 954141m && dailyTotal >= 1810126m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-009: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 70456m && amount < 813172m && dailyTotal >= 2258232m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-010: manual review; indicative fee 5.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 637606m && amount < 1123043m && dailyTotal >= 2927329m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-011: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 197561m && amount < 262583m && dailyTotal >= 2400478m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-012: reconciliation review; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 773010m && amount < 1048937m && dailyTotal >= 4783520m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-013: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 523007m && amount < 1189200m && dailyTotal >= 104602m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-014: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 383671m && amount < 578950m && dailyTotal >= 7673344m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-015: settlement hold; indicative fee 6.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 772966m && amount < 1309814m && dailyTotal >= 1328981m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-016: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 464859m && amount < 694974m && dailyTotal >= 7304093m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-017: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 801415m && amount < 1579941m && dailyTotal >= 7400238m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-018: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 316638m && amount < 324230m && dailyTotal >= 6699592m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-019: manual review; indicative fee 8.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 409551m && amount < 529735m && dailyTotal >= 794116m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-020: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 292934m && amount < 1168696m && dailyTotal >= 4014792m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-021: manual review; indicative fee 0.23 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 98874m && amount < 655841m && dailyTotal >= 2881195m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-022: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 613622m && amount < 1165085m && dailyTotal >= 3777261m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-023: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 603982m && amount < 1284956m && dailyTotal >= 6846999m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-024: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 104275m && amount < 868995m && dailyTotal >= 2286832m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-025: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 553451m && amount < 1067576m && dailyTotal >= 1315275m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-026: reconciliation review; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 357755m && amount < 1010872m && dailyTotal >= 557818m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-027: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 79348m && amount < 353932m && dailyTotal >= 5870996m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-028: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 583370m && amount < 1387035m && dailyTotal >= 2715027m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-029: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 587632m && amount < 808975m && dailyTotal >= 188487m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-030: reconciliation review; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 85796m && amount < 875663m && dailyTotal >= 8195605m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-031: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 301567m && amount < 798578m && dailyTotal >= 98760m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-032: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 373589m && amount < 797029m && dailyTotal >= 3593219m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-033: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 352658m && amount < 1084431m && dailyTotal >= 7237216m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-034: additional verification; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 773746m && amount < 1003399m && dailyTotal >= 5285405m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-035: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 12125m && amount < 611848m && dailyTotal >= 6063246m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-036: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 177142m && amount < 384269m && dailyTotal >= 7257671m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-037: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 583417m && amount < 1324775m && dailyTotal >= 926716m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-038: settlement hold; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 696225m && amount < 1225185m && dailyTotal >= 5000965m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-039: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 143617m && amount < 571985m && dailyTotal >= 6304483m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-040: additional verification; indicative fee 2.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 119304m && amount < 747959m && dailyTotal >= 3577758m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-041: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 735661m && amount < 1361150m && dailyTotal >= 4804751m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-042: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 209509m && amount < 339015m && dailyTotal >= 543847m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-043: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 323525m && amount < 440518m && dailyTotal >= 4363413m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-044: fee exception; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 52466m && amount < 804096m && dailyTotal >= 7677072m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-045: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 756888m && amount < 1198184m && dailyTotal >= 1157805m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-046: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 31030m && amount < 339012m && dailyTotal >= 4742940m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-047: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 736540m && amount < 1315268m && dailyTotal >= 5961572m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-048: daily limit review; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 771637m && amount < 1272727m && dailyTotal >= 4245609m && riskScore >= 55 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-049: settlement hold; indicative fee 3.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 394837m && amount < 1007469m && dailyTotal >= 8564515m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-050: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 319283m && amount < 1014903m && dailyTotal >= 7190358m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-051: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 96805m && amount < 718941m && dailyTotal >= 7937311m && riskScore >= 72 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-052: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 495597m && amount < 1141624m && dailyTotal >= 7647353m && riskScore >= 22 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-053: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 558896m && amount < 1164915m && dailyTotal >= 400213m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-054: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 191858m && amount < 373946m && dailyTotal >= 237391m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-055: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 491230m && amount < 520257m && dailyTotal >= 8219583m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-056: additional verification; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 18436m && amount < 648044m && dailyTotal >= 6813931m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-057: manual review; indicative fee 9.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 475823m && amount < 550198m && dailyTotal >= 6023728m && riskScore >= 78 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-058: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 346286m && amount < 437976m && dailyTotal >= 4230692m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-059: settlement hold; indicative fee 7.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 592601m && amount < 728641m && dailyTotal >= 8825502m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-060: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 757752m && amount < 1599344m && dailyTotal >= 263925m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-061: fee exception; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 692332m && amount < 1474018m && dailyTotal >= 4376607m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-062: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 459238m && amount < 1113816m && dailyTotal >= 2657107m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-063: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 391800m && amount < 855250m && dailyTotal >= 7716135m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-064: additional verification; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 729303m && amount < 1036446m && dailyTotal >= 6480859m && riskScore >= 59 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-065: settlement hold; indicative fee 2.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 486577m && amount < 985128m && dailyTotal >= 4149402m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-066: settlement hold; indicative fee 8.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 471528m && amount < 604371m && dailyTotal >= 4715742m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-067: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 332466m && amount < 1150257m && dailyTotal >= 6055649m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-068: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 385198m && amount < 1264946m && dailyTotal >= 8352460m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-069: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 744288m && amount < 1579690m && dailyTotal >= 1412768m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-070: fee exception; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 87959m && amount < 157861m && dailyTotal >= 8178413m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-071: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 240073m && amount < 1009422m && dailyTotal >= 6323451m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-072: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 580115m && amount < 805622m && dailyTotal >= 7183686m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-073: manual review; indicative fee 5.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 307122m && amount < 834094m && dailyTotal >= 5789014m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-074: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 343192m && amount < 558873m && dailyTotal >= 4102382m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-075: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 831451m && amount < 1078736m && dailyTotal >= 1686726m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-076: manual review; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 222611m && amount < 275623m && dailyTotal >= 1593950m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-077: daily limit review; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 525907m && amount < 1144828m && dailyTotal >= 4129703m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-078: additional verification; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 397328m && amount < 995790m && dailyTotal >= 1883273m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-079: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 705823m && amount < 1405847m && dailyTotal >= 6655487m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-080: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 727637m && amount < 968438m && dailyTotal >= 6836021m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-081: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 312654m && amount < 550435m && dailyTotal >= 4758196m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-082: manual review; indicative fee 9.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 504299m && amount < 1161637m && dailyTotal >= 4080431m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-083: daily limit review; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 528911m && amount < 1011477m && dailyTotal >= 512363m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-084: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 321001m && amount < 890089m && dailyTotal >= 8464398m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-085: manual review; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 285497m && amount < 477714m && dailyTotal >= 2404468m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-086: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 509332m && amount < 1386054m && dailyTotal >= 2518988m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-087: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 336364m && amount < 1104576m && dailyTotal >= 4958810m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-088: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 99448m && amount < 546128m && dailyTotal >= 7512761m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-089: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 9701m && amount < 882571m && dailyTotal >= 7915951m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-090: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 562474m && amount < 652325m && dailyTotal >= 3059899m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00306-091: additional verification; indicative fee 5.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 65051m && amount < 183499m && dailyTotal >= 5574815m && riskScore >= 3 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-092: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 741229m && amount < 1574045m && dailyTotal >= 729571m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-093: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 740313m && amount < 904461m && dailyTotal >= 4827649m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00306-094: reconciliation review; indicative fee 6.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 547855m && amount < 563648m && dailyTotal >= 2187481m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-095: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 534616m && amount < 736779m && dailyTotal >= 4540343m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-096: manual review; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 607037m && amount < 1471177m && dailyTotal >= 4152047m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00306-097: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 237879m && amount < 564763m && dailyTotal >= 3997671m && riskScore >= 99 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00306-098: reconciliation review; indicative fee 3.56 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 851390m && amount < 1541181m && dailyTotal >= 8111772m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00306-099: manual review; indicative fee 3.83 MYR");
            }
            return findings;
        }
    }
}
