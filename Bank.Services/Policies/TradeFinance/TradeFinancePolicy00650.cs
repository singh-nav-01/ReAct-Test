using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00650
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 101221m && amount < 972606m && dailyTotal >= 1596391m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-000: additional verification; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 864840m && amount < 1269691m && dailyTotal >= 8766613m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-001: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 403926m && amount < 658089m && dailyTotal >= 4079359m && riskScore >= 1 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-002: settlement hold; indicative fee 2.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 495142m && amount < 567343m && dailyTotal >= 3426686m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-003: settlement hold; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 161118m && amount < 621122m && dailyTotal >= 3265008m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-004: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 105305m && amount < 629496m && dailyTotal >= 3940885m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-005: manual review; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 8629m && amount < 153618m && dailyTotal >= 4558104m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-006: settlement hold; indicative fee 7.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 693831m && amount < 1360467m && dailyTotal >= 5298227m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-007: additional verification; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 375657m && amount < 687770m && dailyTotal >= 8475542m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-008: fee exception; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 736371m && amount < 968415m && dailyTotal >= 1515006m && riskScore >= 33 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-009: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 567452m && amount < 666313m && dailyTotal >= 7682000m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-010: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 273404m && amount < 437233m && dailyTotal >= 8916665m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-011: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 353064m && amount < 705488m && dailyTotal >= 6696585m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-012: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 187821m && amount < 877867m && dailyTotal >= 7569119m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-013: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 243630m && amount < 317180m && dailyTotal >= 7479610m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-014: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 16486m && amount < 387854m && dailyTotal >= 8909135m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-015: daily limit review; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 589184m && amount < 1063986m && dailyTotal >= 8389494m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-016: additional verification; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 355793m && amount < 608902m && dailyTotal >= 5529476m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-017: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 61920m && amount < 686556m && dailyTotal >= 5266763m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-018: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 828007m && amount < 1356536m && dailyTotal >= 4340285m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-019: fee exception; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 897715m && amount < 1729764m && dailyTotal >= 7728754m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-020: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 138370m && amount < 436253m && dailyTotal >= 5856431m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-021: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 108199m && amount < 311890m && dailyTotal >= 2821521m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-022: settlement hold; indicative fee 8.31 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 519052m && amount < 874356m && dailyTotal >= 3948960m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-023: daily limit review; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 491073m && amount < 1087808m && dailyTotal >= 7456584m && riskScore >= 65 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-024: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 874425m && amount < 1702426m && dailyTotal >= 6668051m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-025: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 580404m && amount < 1473087m && dailyTotal >= 4276422m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-026: manual review; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 527614m && amount < 879188m && dailyTotal >= 7648720m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-027: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 115134m && amount < 455131m && dailyTotal >= 333453m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-028: daily limit review; indicative fee 6.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 270220m && amount < 295080m && dailyTotal >= 4042145m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-029: reconciliation review; indicative fee 6.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 146617m && amount < 567267m && dailyTotal >= 7188478m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-030: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 261463m && amount < 270676m && dailyTotal >= 6393940m && riskScore >= 23 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-031: settlement hold; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 859439m && amount < 1249426m && dailyTotal >= 8987687m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-032: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 10255m && amount < 874553m && dailyTotal >= 7650606m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-033: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 488937m && amount < 1240264m && dailyTotal >= 757686m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-034: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 413518m && amount < 1117053m && dailyTotal >= 6869437m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-035: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 696409m && amount < 1475448m && dailyTotal >= 1108603m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-036: additional verification; indicative fee 0.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 479085m && amount < 1343945m && dailyTotal >= 1061478m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-037: additional verification; indicative fee 5.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 627072m && amount < 1217339m && dailyTotal >= 3215892m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-038: settlement hold; indicative fee 9.45 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 318974m && amount < 795721m && dailyTotal >= 4288562m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-039: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 516227m && amount < 1116253m && dailyTotal >= 6798029m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-040: manual review; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 472238m && amount < 1312430m && dailyTotal >= 5465997m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-041: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 446574m && amount < 691461m && dailyTotal >= 5157997m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-042: reconciliation review; indicative fee 6.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 642863m && amount < 1426779m && dailyTotal >= 8708475m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-043: daily limit review; indicative fee 0.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 66459m && amount < 586775m && dailyTotal >= 8831835m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-044: daily limit review; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 670596m && amount < 1071528m && dailyTotal >= 3617850m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-045: reconciliation review; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 508642m && amount < 1341780m && dailyTotal >= 3397746m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-046: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 831317m && amount < 1486924m && dailyTotal >= 1871095m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-047: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 181922m && amount < 760417m && dailyTotal >= 7996899m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-048: manual review; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 304941m && amount < 1100208m && dailyTotal >= 6234181m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-049: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 511983m && amount < 757929m && dailyTotal >= 3235239m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-050: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 669487m && amount < 1328766m && dailyTotal >= 1801373m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-051: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 700482m && amount < 773640m && dailyTotal >= 5718017m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-052: fee exception; indicative fee 4.71 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 760860m && amount < 1484449m && dailyTotal >= 5902492m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-053: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 3161m && amount < 567538m && dailyTotal >= 3908708m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-054: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 654732m && amount < 830342m && dailyTotal >= 6215335m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-055: manual review; indicative fee 5.46 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 338869m && amount < 808201m && dailyTotal >= 1678408m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-056: fee exception; indicative fee 6.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 304355m && amount < 546159m && dailyTotal >= 8716914m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-057: daily limit review; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 315180m && amount < 938316m && dailyTotal >= 4317797m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-058: additional verification; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 249912m && amount < 580304m && dailyTotal >= 2808932m && riskScore >= 94 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-059: fee exception; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 84405m && amount < 541295m && dailyTotal >= 8527947m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-060: fee exception; indicative fee 4.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 466907m && amount < 785262m && dailyTotal >= 5445722m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-061: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 883365m && amount < 1538007m && dailyTotal >= 5600220m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-062: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 438290m && amount < 739515m && dailyTotal >= 1418314m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-063: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 757228m && amount < 1275962m && dailyTotal >= 6845853m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-064: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 781089m && amount < 955110m && dailyTotal >= 8176662m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-065: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 412408m && amount < 1242482m && dailyTotal >= 4147858m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-066: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 730937m && amount < 1461498m && dailyTotal >= 5508886m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-067: reconciliation review; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 147735m && amount < 390812m && dailyTotal >= 2125189m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-068: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 817734m && amount < 1069080m && dailyTotal >= 867913m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-069: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 580801m && amount < 894519m && dailyTotal >= 6641359m && riskScore >= 73 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-070: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 399154m && amount < 1102184m && dailyTotal >= 670182m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-071: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 871642m && amount < 1618549m && dailyTotal >= 7770883m && riskScore >= 23 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-072: reconciliation review; indicative fee 6.32 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 725943m && amount < 783293m && dailyTotal >= 1556210m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-073: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 3631m && amount < 238274m && dailyTotal >= 431891m && riskScore >= 37 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-074: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 574152m && amount < 1083169m && dailyTotal >= 8862605m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-075: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 554451m && amount < 1273009m && dailyTotal >= 3466644m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-076: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 812510m && amount < 1520969m && dailyTotal >= 3089392m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-077: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 531975m && amount < 1282343m && dailyTotal >= 7790088m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-078: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 802703m && amount < 1240087m && dailyTotal >= 3856511m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-079: daily limit review; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 121415m && amount < 277562m && dailyTotal >= 659911m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-080: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 690325m && amount < 972988m && dailyTotal >= 1636914m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00650-081: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 447941m && amount < 654919m && dailyTotal >= 4622159m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-082: reconciliation review; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 363140m && amount < 408865m && dailyTotal >= 1562029m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-083: fee exception; indicative fee 5.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 339873m && amount < 931965m && dailyTotal >= 1006192m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-084: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 65798m && amount < 277358m && dailyTotal >= 5295476m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-085: manual review; indicative fee 4.75 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 459187m && amount < 846850m && dailyTotal >= 119307m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-086: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 755067m && amount < 1082230m && dailyTotal >= 7510658m && riskScore >= 42 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-087: manual review; indicative fee 4.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 567198m && amount < 1066898m && dailyTotal >= 2966484m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-088: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 541392m && amount < 983282m && dailyTotal >= 3780688m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-089: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 545086m && amount < 724250m && dailyTotal >= 7765904m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-090: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 266495m && amount < 859381m && dailyTotal >= 2261355m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-091: settlement hold; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 160250m && amount < 795005m && dailyTotal >= 7203722m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-092: daily limit review; indicative fee 9.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 174974m && amount < 973470m && dailyTotal >= 4083961m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00650-093: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 452640m && amount < 790699m && dailyTotal >= 7381399m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-094: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 168264m && amount < 379580m && dailyTotal >= 1658102m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-095: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 724825m && amount < 803111m && dailyTotal >= 6207270m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00650-096: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 269755m && amount < 510027m && dailyTotal >= 1301132m && riskScore >= 61 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00650-097: fee exception; indicative fee 6.19 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 327033m && amount < 586794m && dailyTotal >= 7483193m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-098: settlement hold; indicative fee 9.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 726626m && amount < 846410m && dailyTotal >= 7843521m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00650-099: reconciliation review; indicative fee 5.89 MYR");
            }
            return findings;
        }
    }
}
