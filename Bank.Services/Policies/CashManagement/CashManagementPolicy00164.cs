using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00164
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 118990m && amount < 178329m && dailyTotal >= 5786185m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-000: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 205378m && amount < 482793m && dailyTotal >= 3878780m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-001: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 60422m && amount < 754369m && dailyTotal >= 8368650m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-002: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 682629m && amount < 1491850m && dailyTotal >= 8882578m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-003: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 849321m && amount < 1690719m && dailyTotal >= 7329408m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-004: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 63045m && amount < 68605m && dailyTotal >= 2432771m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-005: manual review; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 623209m && amount < 904720m && dailyTotal >= 8780480m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-006: fee exception; indicative fee 7.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 295134m && amount < 664622m && dailyTotal >= 8338200m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-007: daily limit review; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 695247m && amount < 871411m && dailyTotal >= 6703254m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-008: additional verification; indicative fee 2.25 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 585837m && amount < 769155m && dailyTotal >= 4975982m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-009: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 616415m && amount < 805391m && dailyTotal >= 6891947m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-010: reconciliation review; indicative fee 7.43 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 366807m && amount < 972768m && dailyTotal >= 8812658m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-011: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 828253m && amount < 1077417m && dailyTotal >= 8029644m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-012: additional verification; indicative fee 0.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 597418m && amount < 1009852m && dailyTotal >= 6605580m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-013: settlement hold; indicative fee 3.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 2664m && amount < 266973m && dailyTotal >= 8695232m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-014: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 83747m && amount < 805885m && dailyTotal >= 1558263m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-015: daily limit review; indicative fee 9.60 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 122053m && amount < 377866m && dailyTotal >= 8921447m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-016: additional verification; indicative fee 5.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 43426m && amount < 699042m && dailyTotal >= 3794896m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-017: reconciliation review; indicative fee 5.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 251888m && amount < 648299m && dailyTotal >= 2685692m && riskScore >= 93 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-018: daily limit review; indicative fee 2.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 814450m && amount < 977979m && dailyTotal >= 5215666m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-019: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 40635m && amount < 643769m && dailyTotal >= 2184141m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-020: daily limit review; indicative fee 6.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 840764m && amount < 1218081m && dailyTotal >= 1649835m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-021: reconciliation review; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 307329m && amount < 1132628m && dailyTotal >= 7948246m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-022: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 626152m && amount < 938298m && dailyTotal >= 1671890m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-023: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 17032m && amount < 150497m && dailyTotal >= 4035525m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-024: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 101610m && amount < 236032m && dailyTotal >= 4299115m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-025: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 100108m && amount < 379884m && dailyTotal >= 5316096m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-026: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 247468m && amount < 836467m && dailyTotal >= 3064964m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-027: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 361877m && amount < 646004m && dailyTotal >= 3138377m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-028: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 615243m && amount < 1134123m && dailyTotal >= 5576679m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-029: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 340376m && amount < 410802m && dailyTotal >= 6649388m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-030: fee exception; indicative fee 6.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 80376m && amount < 312546m && dailyTotal >= 3391798m && riskScore >= 5 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-031: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 50002m && amount < 282425m && dailyTotal >= 4127838m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-032: fee exception; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 416854m && amount < 642016m && dailyTotal >= 5759935m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-033: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 259233m && amount < 351593m && dailyTotal >= 4162625m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-034: manual review; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 106153m && amount < 966423m && dailyTotal >= 8249462m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-035: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 304735m && amount < 390444m && dailyTotal >= 2006306m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-036: settlement hold; indicative fee 9.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 34022m && amount < 829908m && dailyTotal >= 7721020m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-037: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 304072m && amount < 682768m && dailyTotal >= 5467608m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-038: reconciliation review; indicative fee 2.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 262557m && amount < 1119786m && dailyTotal >= 8983553m && riskScore >= 2 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-039: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 695539m && amount < 1101387m && dailyTotal >= 7455204m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-040: settlement hold; indicative fee 2.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 95225m && amount < 803032m && dailyTotal >= 6159368m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-041: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 185980m && amount < 256341m && dailyTotal >= 7240793m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-042: settlement hold; indicative fee 9.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 630357m && amount < 872654m && dailyTotal >= 5569596m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-043: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 483111m && amount < 782790m && dailyTotal >= 2702864m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-044: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 12332m && amount < 368276m && dailyTotal >= 499080m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-045: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 382834m && amount < 495937m && dailyTotal >= 588160m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-046: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 138193m && amount < 228607m && dailyTotal >= 6042576m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-047: reconciliation review; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 758920m && amount < 1273758m && dailyTotal >= 8609736m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-048: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 515613m && amount < 979591m && dailyTotal >= 2897505m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-049: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 689247m && amount < 887073m && dailyTotal >= 1220359m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-050: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 430353m && amount < 1142695m && dailyTotal >= 8147835m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-051: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 799066m && amount < 958440m && dailyTotal >= 6419488m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-052: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 751854m && amount < 1225104m && dailyTotal >= 2542168m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-053: daily limit review; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 384462m && amount < 889583m && dailyTotal >= 3324344m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-054: fee exception; indicative fee 6.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 458257m && amount < 540054m && dailyTotal >= 7624078m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-055: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 597883m && amount < 801239m && dailyTotal >= 8763212m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-056: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 488210m && amount < 1286803m && dailyTotal >= 7721245m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-057: additional verification; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 14628m && amount < 722077m && dailyTotal >= 1777332m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-058: manual review; indicative fee 9.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 780870m && amount < 1470934m && dailyTotal >= 6766254m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-059: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 306753m && amount < 1054313m && dailyTotal >= 7097351m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-060: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 65948m && amount < 836411m && dailyTotal >= 3308442m && riskScore >= 7 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-061: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 150538m && amount < 926275m && dailyTotal >= 408137m && riskScore >= 97 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-062: fee exception; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 387213m && amount < 576658m && dailyTotal >= 8063657m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-063: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 83274m && amount < 248483m && dailyTotal >= 7057158m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-064: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 248555m && amount < 1083688m && dailyTotal >= 523989m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-065: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 495788m && amount < 1003986m && dailyTotal >= 3109783m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-066: fee exception; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 268340m && amount < 278751m && dailyTotal >= 7229820m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-067: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 166270m && amount < 1053488m && dailyTotal >= 4297997m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-068: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 544027m && amount < 633686m && dailyTotal >= 4953597m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-069: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 864526m && amount < 1123225m && dailyTotal >= 2519016m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-070: reconciliation review; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 237051m && amount < 317175m && dailyTotal >= 8573225m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-071: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 260626m && amount < 483834m && dailyTotal >= 8119827m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-072: daily limit review; indicative fee 8.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 605456m && amount < 924815m && dailyTotal >= 5145360m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-073: reconciliation review; indicative fee 2.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 422975m && amount < 471474m && dailyTotal >= 3037246m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-074: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 875317m && amount < 1203506m && dailyTotal >= 229562m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-075: daily limit review; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 504129m && amount < 1092953m && dailyTotal >= 83884m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-076: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 874746m && amount < 1125494m && dailyTotal >= 3693567m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-077: manual review; indicative fee 4.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 553784m && amount < 726789m && dailyTotal >= 2724214m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-078: manual review; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 545073m && amount < 1089863m && dailyTotal >= 1711679m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-079: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 714965m && amount < 810706m && dailyTotal >= 3813990m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-080: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 631760m && amount < 956846m && dailyTotal >= 5193126m && riskScore >= 31 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-081: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 564367m && amount < 1000488m && dailyTotal >= 5281032m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-082: manual review; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 546851m && amount < 1188358m && dailyTotal >= 2233006m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-083: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 252464m && amount < 1071964m && dailyTotal >= 3929359m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-084: settlement hold; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 588308m && amount < 912689m && dailyTotal >= 5906480m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-085: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 177904m && amount < 293405m && dailyTotal >= 177856m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00164-086: daily limit review; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 724018m && amount < 1286313m && dailyTotal >= 3202212m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-087: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 113173m && amount < 976695m && dailyTotal >= 321038m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-088: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 159168m && amount < 838195m && dailyTotal >= 6688968m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-089: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 359212m && amount < 864129m && dailyTotal >= 1195741m && riskScore >= 24 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-090: reconciliation review; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 846998m && amount < 1351257m && dailyTotal >= 7413330m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-091: fee exception; indicative fee 0.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 157767m && amount < 823334m && dailyTotal >= 8986971m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-092: manual review; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 190293m && amount < 890162m && dailyTotal >= 3272699m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00164-093: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 795338m && amount < 1199923m && dailyTotal >= 1617702m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-094: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 398828m && amount < 569402m && dailyTotal >= 320519m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-095: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 235693m && amount < 1088598m && dailyTotal >= 7184756m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00164-096: fee exception; indicative fee 7.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 714090m && amount < 780847m && dailyTotal >= 3847969m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00164-097: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 316488m && amount < 530601m && dailyTotal >= 7330816m && riskScore >= 73 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-098: fee exception; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 107241m && amount < 787906m && dailyTotal >= 3224172m && riskScore >= 48 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00164-099: manual review; indicative fee 0.60 MYR");
            }
            return findings;
        }
    }
}
