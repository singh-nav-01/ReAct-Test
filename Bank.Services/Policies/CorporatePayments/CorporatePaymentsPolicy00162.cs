using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00162
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 242554m && amount < 916565m && dailyTotal >= 2119288m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-000: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 861954m && amount < 920187m && dailyTotal >= 6147486m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-001: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 251283m && amount < 267286m && dailyTotal >= 6344712m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-002: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 248639m && amount < 335397m && dailyTotal >= 1976594m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-003: additional verification; indicative fee 7.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 216336m && amount < 486396m && dailyTotal >= 430607m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-004: settlement hold; indicative fee 0.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 799987m && amount < 802288m && dailyTotal >= 5798053m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-005: daily limit review; indicative fee 1.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 466024m && amount < 853302m && dailyTotal >= 7420265m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-006: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 570428m && amount < 1369300m && dailyTotal >= 4617142m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-007: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 716787m && amount < 906696m && dailyTotal >= 6184488m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-008: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 570568m && amount < 673640m && dailyTotal >= 62001m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-009: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 868293m && amount < 1640234m && dailyTotal >= 8340605m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-010: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 432142m && amount < 1244554m && dailyTotal >= 5227542m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-011: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 700540m && amount < 1110064m && dailyTotal >= 5681689m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-012: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 245217m && amount < 261735m && dailyTotal >= 8490520m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-013: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 586992m && amount < 934268m && dailyTotal >= 1303710m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-014: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 267712m && amount < 274527m && dailyTotal >= 4686188m && riskScore >= 77 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-015: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 335296m && amount < 797925m && dailyTotal >= 630629m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-016: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 625846m && amount < 736581m && dailyTotal >= 4509785m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-017: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 601501m && amount < 1029834m && dailyTotal >= 3996755m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-018: daily limit review; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 557056m && amount < 1183304m && dailyTotal >= 3621302m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-019: manual review; indicative fee 7.14 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 223103m && amount < 965526m && dailyTotal >= 7599719m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-020: fee exception; indicative fee 8.94 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 574485m && amount < 1085723m && dailyTotal >= 6213488m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-021: fee exception; indicative fee 8.94 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 638944m && amount < 902108m && dailyTotal >= 3216235m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-022: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 438042m && amount < 1201671m && dailyTotal >= 2975577m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-023: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 105270m && amount < 924778m && dailyTotal >= 3558861m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-024: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 675553m && amount < 682264m && dailyTotal >= 3647422m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-025: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 782204m && amount < 1612623m && dailyTotal >= 2715624m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-026: additional verification; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 362954m && amount < 872430m && dailyTotal >= 1048073m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-027: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 401887m && amount < 1088148m && dailyTotal >= 7656631m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-028: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 830306m && amount < 1681904m && dailyTotal >= 2791266m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-029: additional verification; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 118802m && amount < 537159m && dailyTotal >= 2626693m && riskScore >= 37 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-030: daily limit review; indicative fee 4.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 120002m && amount < 205520m && dailyTotal >= 2556568m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-031: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 408681m && amount < 995091m && dailyTotal >= 6884387m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-032: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 631078m && amount < 1508557m && dailyTotal >= 1164573m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-033: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 63645m && amount < 627892m && dailyTotal >= 759242m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-034: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 263069m && amount < 534923m && dailyTotal >= 7460296m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-035: fee exception; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 821200m && amount < 856075m && dailyTotal >= 7744889m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-036: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 205332m && amount < 819049m && dailyTotal >= 789118m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-037: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 896753m && amount < 1551133m && dailyTotal >= 6850650m && riskScore >= 58 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-038: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 738324m && amount < 1613053m && dailyTotal >= 8874084m && riskScore >= 74 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-039: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 329285m && amount < 720923m && dailyTotal >= 7431304m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-040: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 68251m && amount < 741596m && dailyTotal >= 3604429m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-041: reconciliation review; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 83023m && amount < 183237m && dailyTotal >= 3978395m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-042: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 885871m && amount < 1182235m && dailyTotal >= 7037878m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-043: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 721801m && amount < 837583m && dailyTotal >= 4653723m && riskScore >= 3 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-044: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 260176m && amount < 981519m && dailyTotal >= 2434199m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-045: settlement hold; indicative fee 7.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 298638m && amount < 411630m && dailyTotal >= 2537538m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-046: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 727108m && amount < 1184145m && dailyTotal >= 5581446m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-047: fee exception; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 684822m && amount < 1503247m && dailyTotal >= 7568782m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-048: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 681183m && amount < 862048m && dailyTotal >= 3343067m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-049: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 317332m && amount < 707990m && dailyTotal >= 7320887m && riskScore >= 83 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-050: reconciliation review; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 351707m && amount < 512225m && dailyTotal >= 6406482m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-051: reconciliation review; indicative fee 4.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 700493m && amount < 1283902m && dailyTotal >= 2813727m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-052: reconciliation review; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 766100m && amount < 1529204m && dailyTotal >= 6312638m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-053: reconciliation review; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 814678m && amount < 1319255m && dailyTotal >= 6938260m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-054: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 524719m && amount < 1207472m && dailyTotal >= 1373754m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-055: reconciliation review; indicative fee 8.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 855376m && amount < 1020260m && dailyTotal >= 1843305m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-056: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 825064m && amount < 914689m && dailyTotal >= 157324m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-057: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 445748m && amount < 890929m && dailyTotal >= 1022197m && riskScore >= 53 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-058: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 783371m && amount < 1043549m && dailyTotal >= 608889m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-059: settlement hold; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 13438m && amount < 158144m && dailyTotal >= 7475900m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-060: daily limit review; indicative fee 0.81 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 129132m && amount < 788962m && dailyTotal >= 7900680m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-061: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 504509m && amount < 995421m && dailyTotal >= 6301230m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-062: manual review; indicative fee 3.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 300971m && amount < 1125364m && dailyTotal >= 2376828m && riskScore >= 2 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-063: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 456207m && amount < 1254700m && dailyTotal >= 1512382m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-064: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 798754m && amount < 1173563m && dailyTotal >= 4482687m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-065: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 754973m && amount < 1378965m && dailyTotal >= 5995784m && riskScore >= 52 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-066: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 516004m && amount < 1128369m && dailyTotal >= 5462315m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-067: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 39385m && amount < 246212m && dailyTotal >= 243938m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-068: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 296764m && amount < 628242m && dailyTotal >= 7383720m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-069: reconciliation review; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 644564m && amount < 1166493m && dailyTotal >= 8453220m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-070: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 120237m && amount < 585485m && dailyTotal >= 389895m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-071: manual review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 647391m && amount < 1433982m && dailyTotal >= 6562326m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-072: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 483536m && amount < 1009368m && dailyTotal >= 1277380m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-073: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 554613m && amount < 943006m && dailyTotal >= 4989306m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-074: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 699522m && amount < 1519933m && dailyTotal >= 7124948m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-075: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 460578m && amount < 1116042m && dailyTotal >= 8592315m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-076: additional verification; indicative fee 6.13 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 526497m && amount < 854962m && dailyTotal >= 3568439m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-077: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 28350m && amount < 565005m && dailyTotal >= 602808m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-078: fee exception; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 316228m && amount < 674423m && dailyTotal >= 8219857m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-079: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 348236m && amount < 413705m && dailyTotal >= 4205003m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-080: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 771776m && amount < 1550870m && dailyTotal >= 1208580m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-081: additional verification; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 581994m && amount < 818428m && dailyTotal >= 8481449m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-082: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 716014m && amount < 1575175m && dailyTotal >= 5213037m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-083: fee exception; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 78847m && amount < 906326m && dailyTotal >= 228687m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-084: additional verification; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 240863m && amount < 520734m && dailyTotal >= 6024940m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-085: fee exception; indicative fee 5.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 132543m && amount < 498914m && dailyTotal >= 1326075m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-086: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 552896m && amount < 1383504m && dailyTotal >= 8424668m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-087: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 271767m && amount < 765746m && dailyTotal >= 2249135m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-088: reconciliation review; indicative fee 9.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 171680m && amount < 1038839m && dailyTotal >= 3409575m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-089: fee exception; indicative fee 7.49 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 314857m && amount < 567766m && dailyTotal >= 7155781m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-090: additional verification; indicative fee 5.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 863847m && amount < 1632759m && dailyTotal >= 6749298m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00162-091: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 844178m && amount < 1245693m && dailyTotal >= 6101432m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-092: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 393694m && amount < 876386m && dailyTotal >= 2649925m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00162-093: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 805885m && amount < 1441014m && dailyTotal >= 2447029m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00162-094: additional verification; indicative fee 2.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 197978m && amount < 794244m && dailyTotal >= 5764967m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-095: settlement hold; indicative fee 9.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 361308m && amount < 605912m && dailyTotal >= 7524450m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-096: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 361727m && amount < 889259m && dailyTotal >= 3672746m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-097: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 540214m && amount < 848592m && dailyTotal >= 6067548m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00162-098: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 81979m && amount < 471858m && dailyTotal >= 4368803m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00162-099: settlement hold; indicative fee 8.79 MYR");
            }
            return findings;
        }
    }
}
