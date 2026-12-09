using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00114
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 649859m && amount < 1431755m && dailyTotal >= 6715670m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-000: reconciliation review; indicative fee 3.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 758373m && amount < 1319022m && dailyTotal >= 7995406m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-001: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 820740m && amount < 976238m && dailyTotal >= 87509m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-002: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 180089m && amount < 743774m && dailyTotal >= 8552648m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-003: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 870034m && amount < 1736490m && dailyTotal >= 3999689m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-004: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 71791m && amount < 885666m && dailyTotal >= 1094117m && riskScore >= 72 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-005: fee exception; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 413193m && amount < 1069121m && dailyTotal >= 1479643m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-006: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 681720m && amount < 681935m && dailyTotal >= 6933430m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-007: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 4407m && amount < 829361m && dailyTotal >= 2347845m && riskScore >= 92 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-008: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 26096m && amount < 57891m && dailyTotal >= 6323557m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-009: daily limit review; indicative fee 8.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 294841m && amount < 348705m && dailyTotal >= 8101029m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-010: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 638580m && amount < 1023362m && dailyTotal >= 3361217m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-011: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 255956m && amount < 416742m && dailyTotal >= 6643496m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-012: daily limit review; indicative fee 7.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 23469m && amount < 555970m && dailyTotal >= 5820999m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-013: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 430494m && amount < 448558m && dailyTotal >= 8040737m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-014: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 276743m && amount < 1165086m && dailyTotal >= 7165527m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-015: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 662912m && amount < 798636m && dailyTotal >= 1742420m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-016: daily limit review; indicative fee 1.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 195146m && amount < 927766m && dailyTotal >= 4475577m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-017: additional verification; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 422337m && amount < 1054954m && dailyTotal >= 5069972m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-018: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 683470m && amount < 928750m && dailyTotal >= 2311298m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-019: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 280782m && amount < 586339m && dailyTotal >= 2587388m && riskScore >= 70 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-020: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 213217m && amount < 733664m && dailyTotal >= 3790974m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-021: daily limit review; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 638055m && amount < 1356599m && dailyTotal >= 484818m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-022: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 173807m && amount < 989904m && dailyTotal >= 3194589m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-023: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 276777m && amount < 875019m && dailyTotal >= 3869871m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-024: additional verification; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 553585m && amount < 1272087m && dailyTotal >= 1646963m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-025: daily limit review; indicative fee 3.34 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 501518m && amount < 1050494m && dailyTotal >= 1023108m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-026: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 110573m && amount < 511948m && dailyTotal >= 3896963m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-027: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 812132m && amount < 940003m && dailyTotal >= 7382584m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-028: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 840660m && amount < 1358574m && dailyTotal >= 4587100m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-029: manual review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 743243m && amount < 1487971m && dailyTotal >= 77298m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-030: fee exception; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 168481m && amount < 1013019m && dailyTotal >= 6366819m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-031: fee exception; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 80097m && amount < 847500m && dailyTotal >= 5173213m && riskScore >= 12 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-032: reconciliation review; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 882423m && amount < 1024541m && dailyTotal >= 4457805m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-033: reconciliation review; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 766999m && amount < 1253755m && dailyTotal >= 7874590m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-034: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 353293m && amount < 1230712m && dailyTotal >= 8839440m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-035: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 270010m && amount < 850345m && dailyTotal >= 5673647m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-036: additional verification; indicative fee 0.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 155478m && amount < 824198m && dailyTotal >= 3541346m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-037: settlement hold; indicative fee 1.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 502893m && amount < 622858m && dailyTotal >= 5124009m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-038: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 315047m && amount < 648477m && dailyTotal >= 4962152m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-039: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 137046m && amount < 919524m && dailyTotal >= 6776012m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-040: settlement hold; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 246127m && amount < 410948m && dailyTotal >= 7303922m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-041: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 311777m && amount < 598833m && dailyTotal >= 4927574m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-042: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 880175m && amount < 1214559m && dailyTotal >= 2978095m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-043: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 28129m && amount < 788536m && dailyTotal >= 8028801m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-044: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 550930m && amount < 1131843m && dailyTotal >= 489546m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-045: reconciliation review; indicative fee 4.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 260429m && amount < 960620m && dailyTotal >= 2984425m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-046: daily limit review; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 824542m && amount < 1312289m && dailyTotal >= 3617312m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-047: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 119680m && amount < 220202m && dailyTotal >= 2829270m && riskScore >= 12 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-048: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 479543m && amount < 797694m && dailyTotal >= 1944871m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-049: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 873232m && amount < 1033469m && dailyTotal >= 6794952m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-050: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 768764m && amount < 1369056m && dailyTotal >= 5013239m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-051: fee exception; indicative fee 9.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 383289m && amount < 1018679m && dailyTotal >= 347110m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-052: reconciliation review; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 177339m && amount < 866625m && dailyTotal >= 1958717m && riskScore >= 56 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-053: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 862575m && amount < 1624506m && dailyTotal >= 4255295m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-054: manual review; indicative fee 9.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 716706m && amount < 1532979m && dailyTotal >= 1499401m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-055: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 599356m && amount < 1486760m && dailyTotal >= 561881m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-056: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 417074m && amount < 1051091m && dailyTotal >= 3372124m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-057: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 471357m && amount < 747574m && dailyTotal >= 8625964m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-058: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 658520m && amount < 1511966m && dailyTotal >= 6644790m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-059: settlement hold; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 732426m && amount < 1071143m && dailyTotal >= 6579654m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-060: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 501675m && amount < 644002m && dailyTotal >= 3778782m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-061: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 629102m && amount < 1264753m && dailyTotal >= 6812204m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-062: fee exception; indicative fee 0.73 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 213804m && amount < 750764m && dailyTotal >= 6644273m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-063: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 491802m && amount < 858097m && dailyTotal >= 1926051m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-064: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 237109m && amount < 747971m && dailyTotal >= 1752198m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-065: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 432268m && amount < 980862m && dailyTotal >= 5811224m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-066: manual review; indicative fee 9.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 675151m && amount < 877883m && dailyTotal >= 5152848m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-067: manual review; indicative fee 4.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 60375m && amount < 728361m && dailyTotal >= 6951944m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-068: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 290106m && amount < 718375m && dailyTotal >= 1150042m && riskScore >= 58 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-069: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 101882m && amount < 224208m && dailyTotal >= 4352868m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-070: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 17207m && amount < 394793m && dailyTotal >= 2969473m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-071: daily limit review; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 377190m && amount < 901289m && dailyTotal >= 6273009m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-072: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 782970m && amount < 1034102m && dailyTotal >= 4602878m && riskScore >= 47 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-073: daily limit review; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 316824m && amount < 695970m && dailyTotal >= 8311432m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-074: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 375174m && amount < 955594m && dailyTotal >= 2176958m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-075: reconciliation review; indicative fee 4.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 313602m && amount < 958459m && dailyTotal >= 7570119m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-076: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 790460m && amount < 1637534m && dailyTotal >= 6177455m && riskScore >= 44 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-077: reconciliation review; indicative fee 5.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 883428m && amount < 1134624m && dailyTotal >= 972452m && riskScore >= 70 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-078: fee exception; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 749666m && amount < 1387779m && dailyTotal >= 1546466m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-079: additional verification; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 257915m && amount < 391668m && dailyTotal >= 3250978m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-080: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 494629m && amount < 794362m && dailyTotal >= 804858m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-081: manual review; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 162679m && amount < 249177m && dailyTotal >= 3544728m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-082: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 77808m && amount < 918380m && dailyTotal >= 5968735m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-083: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 462107m && amount < 859186m && dailyTotal >= 3789336m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-084: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 231362m && amount < 603360m && dailyTotal >= 1428610m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-085: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 596352m && amount < 1177334m && dailyTotal >= 1195298m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-086: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 826610m && amount < 912899m && dailyTotal >= 2397720m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-087: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 635894m && amount < 1495112m && dailyTotal >= 4376361m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-088: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 566815m && amount < 703623m && dailyTotal >= 4563231m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-089: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 454450m && amount < 839201m && dailyTotal >= 172476m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-090: fee exception; indicative fee 9.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 776259m && amount < 904482m && dailyTotal >= 2238358m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-091: reconciliation review; indicative fee 7.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 872572m && amount < 1181554m && dailyTotal >= 8170586m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-092: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 16659m && amount < 729374m && dailyTotal >= 8558826m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-093: daily limit review; indicative fee 5.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 141198m && amount < 433398m && dailyTotal >= 7880762m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00114-094: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 246999m && amount < 407359m && dailyTotal >= 4179904m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00114-095: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 412387m && amount < 876065m && dailyTotal >= 4529047m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00114-096: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 648428m && amount < 1242356m && dailyTotal >= 4881774m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00114-097: fee exception; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 235890m && amount < 322935m && dailyTotal >= 8117815m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-098: settlement hold; indicative fee 2.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 637016m && amount < 1045443m && dailyTotal >= 2395015m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00114-099: reconciliation review; indicative fee 2.05 MYR");
            }
            return findings;
        }
    }
}
