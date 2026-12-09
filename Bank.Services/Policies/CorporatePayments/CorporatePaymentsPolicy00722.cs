using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00722
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 732425m && amount < 1403292m && dailyTotal >= 4595410m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-000: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 349829m && amount < 413462m && dailyTotal >= 8708512m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-001: fee exception; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 898705m && amount < 916853m && dailyTotal >= 4368446m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-002: settlement hold; indicative fee 0.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 879545m && amount < 1123366m && dailyTotal >= 4094338m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-003: additional verification; indicative fee 3.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 656914m && amount < 1406546m && dailyTotal >= 641802m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-004: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 403596m && amount < 838303m && dailyTotal >= 8640183m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-005: settlement hold; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 698414m && amount < 1591869m && dailyTotal >= 3882731m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-006: daily limit review; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 722582m && amount < 1554319m && dailyTotal >= 3807111m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-007: fee exception; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 159910m && amount < 311991m && dailyTotal >= 2883254m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-008: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 747563m && amount < 770668m && dailyTotal >= 5878888m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-009: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 471990m && amount < 1069015m && dailyTotal >= 2210611m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-010: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 711307m && amount < 1378339m && dailyTotal >= 2629538m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-011: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 455565m && amount < 1010573m && dailyTotal >= 7533899m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-012: reconciliation review; indicative fee 7.36 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 540512m && amount < 685538m && dailyTotal >= 1489577m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-013: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 533155m && amount < 1157069m && dailyTotal >= 1963387m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-014: fee exception; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 57560m && amount < 114496m && dailyTotal >= 2654563m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-015: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 398315m && amount < 606975m && dailyTotal >= 8656847m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-016: reconciliation review; indicative fee 1.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 595497m && amount < 1313908m && dailyTotal >= 2428879m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-017: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 40191m && amount < 778996m && dailyTotal >= 1245671m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-018: daily limit review; indicative fee 2.70 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 479642m && amount < 978217m && dailyTotal >= 823977m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-019: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 713064m && amount < 1531397m && dailyTotal >= 7080001m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-020: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 193303m && amount < 608723m && dailyTotal >= 497219m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-021: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 340714m && amount < 1099424m && dailyTotal >= 91595m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-022: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 854166m && amount < 1410305m && dailyTotal >= 7433067m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-023: fee exception; indicative fee 1.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 422796m && amount < 1089295m && dailyTotal >= 8456082m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-024: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 84679m && amount < 535487m && dailyTotal >= 4443607m && riskScore >= 56 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-025: manual review; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 527781m && amount < 646039m && dailyTotal >= 1906030m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-026: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 610690m && amount < 826540m && dailyTotal >= 6039441m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-027: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 584422m && amount < 1153730m && dailyTotal >= 337593m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-028: settlement hold; indicative fee 1.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 531528m && amount < 961860m && dailyTotal >= 1724136m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-029: daily limit review; indicative fee 8.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 768663m && amount < 1521554m && dailyTotal >= 1618872m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-030: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 721175m && amount < 951824m && dailyTotal >= 3084394m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-031: reconciliation review; indicative fee 2.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 351101m && amount < 646976m && dailyTotal >= 6514612m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-032: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 74481m && amount < 829607m && dailyTotal >= 3571492m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-033: daily limit review; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 385778m && amount < 1002524m && dailyTotal >= 7560443m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-034: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 210487m && amount < 847204m && dailyTotal >= 4813404m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-035: fee exception; indicative fee 4.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 393727m && amount < 1184924m && dailyTotal >= 7849888m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-036: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 501461m && amount < 1252429m && dailyTotal >= 646565m && riskScore >= 62 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-037: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 237641m && amount < 917302m && dailyTotal >= 2377972m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-038: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 184634m && amount < 206438m && dailyTotal >= 2403484m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-039: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 249566m && amount < 874274m && dailyTotal >= 3854110m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-040: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 885935m && amount < 1488268m && dailyTotal >= 5441187m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-041: reconciliation review; indicative fee 4.75 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 819886m && amount < 1130112m && dailyTotal >= 3797830m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-042: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 240959m && amount < 462722m && dailyTotal >= 5109725m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-043: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 690710m && amount < 802054m && dailyTotal >= 5244033m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-044: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 340626m && amount < 752529m && dailyTotal >= 2383478m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-045: manual review; indicative fee 9.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 217514m && amount < 1073744m && dailyTotal >= 7283943m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-046: additional verification; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 770756m && amount < 1611046m && dailyTotal >= 3351108m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-047: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 343898m && amount < 549152m && dailyTotal >= 7864091m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-048: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 649495m && amount < 774690m && dailyTotal >= 2469277m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-049: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 373734m && amount < 825582m && dailyTotal >= 7267569m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-050: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 257998m && amount < 905180m && dailyTotal >= 4259105m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-051: additional verification; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 133095m && amount < 233461m && dailyTotal >= 5779155m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-052: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 97333m && amount < 334440m && dailyTotal >= 6419666m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-053: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 607234m && amount < 875110m && dailyTotal >= 2706459m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-054: manual review; indicative fee 9.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 159775m && amount < 775398m && dailyTotal >= 1606093m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-055: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 51102m && amount < 470134m && dailyTotal >= 7794238m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-056: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 557035m && amount < 929004m && dailyTotal >= 4937857m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-057: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 76660m && amount < 175498m && dailyTotal >= 4653187m && riskScore >= 28 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-058: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 436480m && amount < 1221040m && dailyTotal >= 3443256m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-059: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 618618m && amount < 773401m && dailyTotal >= 3826294m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-060: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 147821m && amount < 955495m && dailyTotal >= 4729527m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-061: settlement hold; indicative fee 6.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 865636m && amount < 869825m && dailyTotal >= 7290191m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-062: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 786335m && amount < 957529m && dailyTotal >= 5371397m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-063: additional verification; indicative fee 9.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 209109m && amount < 878675m && dailyTotal >= 5716799m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-064: reconciliation review; indicative fee 5.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 34875m && amount < 557720m && dailyTotal >= 4108355m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-065: settlement hold; indicative fee 1.48 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 353493m && amount < 601775m && dailyTotal >= 1439202m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-066: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 157827m && amount < 708078m && dailyTotal >= 2640696m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-067: manual review; indicative fee 1.83 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 487133m && amount < 1051947m && dailyTotal >= 6404317m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-068: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 249176m && amount < 505184m && dailyTotal >= 3028973m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-069: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 99700m && amount < 511529m && dailyTotal >= 4604463m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-070: additional verification; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 560966m && amount < 840235m && dailyTotal >= 7351082m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-071: additional verification; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 459980m && amount < 1244889m && dailyTotal >= 2389728m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-072: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 264059m && amount < 660941m && dailyTotal >= 1582712m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-073: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 266017m && amount < 497879m && dailyTotal >= 8804264m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-074: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 844706m && amount < 901158m && dailyTotal >= 3210960m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-075: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 257624m && amount < 493467m && dailyTotal >= 8472224m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-076: daily limit review; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 877456m && amount < 990124m && dailyTotal >= 5687923m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-077: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 615479m && amount < 1281877m && dailyTotal >= 3992550m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-078: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 371936m && amount < 1237818m && dailyTotal >= 451106m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-079: daily limit review; indicative fee 2.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 315221m && amount < 601026m && dailyTotal >= 7480494m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-080: daily limit review; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 380768m && amount < 685475m && dailyTotal >= 1459965m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-081: fee exception; indicative fee 4.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 356759m && amount < 1243665m && dailyTotal >= 6929450m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-082: daily limit review; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 845017m && amount < 1596940m && dailyTotal >= 41786m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-083: reconciliation review; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 445988m && amount < 478073m && dailyTotal >= 7491586m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-084: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 381973m && amount < 1052316m && dailyTotal >= 6613754m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-085: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 180561m && amount < 1019871m && dailyTotal >= 8947021m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-086: daily limit review; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 561090m && amount < 636199m && dailyTotal >= 8847893m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-087: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 326779m && amount < 751029m && dailyTotal >= 8915306m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-088: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 467549m && amount < 573130m && dailyTotal >= 3273639m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00722-089: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 755202m && amount < 912522m && dailyTotal >= 1174735m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-090: fee exception; indicative fee 4.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 849779m && amount < 934250m && dailyTotal >= 2177928m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-091: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 370175m && amount < 777760m && dailyTotal >= 7671342m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-092: reconciliation review; indicative fee 2.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 233217m && amount < 721943m && dailyTotal >= 1985714m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-093: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 755652m && amount < 1068345m && dailyTotal >= 7370818m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-094: additional verification; indicative fee 8.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 239386m && amount < 414492m && dailyTotal >= 6614105m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00722-095: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 521499m && amount < 1331800m && dailyTotal >= 2943335m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00722-096: manual review; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 240771m && amount < 1119652m && dailyTotal >= 6846130m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00722-097: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 56575m && amount < 451236m && dailyTotal >= 67227m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-098: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 113832m && amount < 433685m && dailyTotal >= 7362090m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00722-099: manual review; indicative fee 1.71 MYR");
            }
            return findings;
        }
    }
}
