using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00568
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 503368m && amount < 503664m && dailyTotal >= 6183878m && riskScore >= 23 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-000: manual review; indicative fee 0.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 247730m && amount < 458847m && dailyTotal >= 2588761m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-001: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 3466m && amount < 492744m && dailyTotal >= 1313819m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-002: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 374687m && amount < 1240835m && dailyTotal >= 6155552m && riskScore >= 73 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-003: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 785448m && amount < 1246010m && dailyTotal >= 7529990m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-004: additional verification; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 455004m && amount < 750501m && dailyTotal >= 920305m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-005: additional verification; indicative fee 2.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 671653m && amount < 1163644m && dailyTotal >= 3824091m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-006: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 57920m && amount < 920098m && dailyTotal >= 3246801m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-007: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 491419m && amount < 1110631m && dailyTotal >= 2080550m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-008: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 559423m && amount < 844557m && dailyTotal >= 3919341m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-009: fee exception; indicative fee 2.80 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 806581m && amount < 949519m && dailyTotal >= 1374934m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-010: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 292184m && amount < 1109693m && dailyTotal >= 2214701m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-011: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 94287m && amount < 429430m && dailyTotal >= 8685948m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-012: reconciliation review; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 540372m && amount < 558095m && dailyTotal >= 6323742m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-013: manual review; indicative fee 9.03 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 624644m && amount < 1279337m && dailyTotal >= 6302799m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-014: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 480904m && amount < 1044394m && dailyTotal >= 3240376m && riskScore >= 80 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-015: fee exception; indicative fee 5.31 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 239929m && amount < 365661m && dailyTotal >= 7653264m && riskScore >= 48 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-016: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 582270m && amount < 1108633m && dailyTotal >= 7927662m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-017: settlement hold; indicative fee 0.01 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 452264m && amount < 1333644m && dailyTotal >= 1971029m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-018: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 522871m && amount < 547070m && dailyTotal >= 2844167m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-019: settlement hold; indicative fee 2.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 897615m && amount < 1403577m && dailyTotal >= 50825m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-020: additional verification; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 499508m && amount < 595664m && dailyTotal >= 8497300m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-021: additional verification; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 280277m && amount < 366256m && dailyTotal >= 3330718m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-022: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 382694m && amount < 432272m && dailyTotal >= 5972681m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-023: fee exception; indicative fee 3.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 664420m && amount < 1553471m && dailyTotal >= 2972479m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-024: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 737054m && amount < 891367m && dailyTotal >= 3103035m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-025: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 526424m && amount < 1024344m && dailyTotal >= 5826760m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-026: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 102372m && amount < 900337m && dailyTotal >= 7724585m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-027: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 466791m && amount < 476024m && dailyTotal >= 7299317m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-028: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 872511m && amount < 1173547m && dailyTotal >= 8428718m && riskScore >= 59 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-029: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 211986m && amount < 1087498m && dailyTotal >= 4778844m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-030: manual review; indicative fee 6.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 831223m && amount < 1614071m && dailyTotal >= 1893962m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-031: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 762520m && amount < 1208190m && dailyTotal >= 4635086m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-032: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 588088m && amount < 1094121m && dailyTotal >= 7517324m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-033: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 152922m && amount < 578885m && dailyTotal >= 5136531m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-034: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 442444m && amount < 1140962m && dailyTotal >= 6840393m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-035: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 809836m && amount < 1178656m && dailyTotal >= 3776485m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-036: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 829662m && amount < 849137m && dailyTotal >= 7776736m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-037: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 249822m && amount < 809400m && dailyTotal >= 2198203m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-038: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 438391m && amount < 657873m && dailyTotal >= 3708598m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-039: fee exception; indicative fee 9.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 129824m && amount < 306861m && dailyTotal >= 4403329m && riskScore >= 62 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-040: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 546368m && amount < 1409701m && dailyTotal >= 1415380m && riskScore >= 54 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-041: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 22359m && amount < 338109m && dailyTotal >= 5788184m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-042: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 394693m && amount < 997047m && dailyTotal >= 8275062m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-043: daily limit review; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 263044m && amount < 511030m && dailyTotal >= 5403356m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-044: settlement hold; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 418954m && amount < 502321m && dailyTotal >= 692256m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-045: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 752432m && amount < 1535614m && dailyTotal >= 2687235m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-046: additional verification; indicative fee 5.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 5388m && amount < 68793m && dailyTotal >= 7440819m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-047: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 708965m && amount < 1079294m && dailyTotal >= 2575888m && riskScore >= 76 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-048: additional verification; indicative fee 4.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 668699m && amount < 1054090m && dailyTotal >= 3665190m && riskScore >= 41 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-049: manual review; indicative fee 6.56 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 661732m && amount < 772969m && dailyTotal >= 1035592m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-050: settlement hold; indicative fee 1.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 828763m && amount < 1393584m && dailyTotal >= 8809913m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-051: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 597585m && amount < 1258001m && dailyTotal >= 663852m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-052: reconciliation review; indicative fee 7.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 177932m && amount < 233832m && dailyTotal >= 2093040m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-053: reconciliation review; indicative fee 4.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 666019m && amount < 919056m && dailyTotal >= 6244560m && riskScore >= 74 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-054: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 864829m && amount < 938329m && dailyTotal >= 1887192m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-055: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 223143m && amount < 360968m && dailyTotal >= 1336342m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-056: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 705592m && amount < 1313555m && dailyTotal >= 6373532m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-057: daily limit review; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 395886m && amount < 604914m && dailyTotal >= 8292493m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-058: settlement hold; indicative fee 3.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 338859m && amount < 1063156m && dailyTotal >= 3258849m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-059: settlement hold; indicative fee 3.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 854698m && amount < 971485m && dailyTotal >= 1319647m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-060: settlement hold; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 489418m && amount < 888960m && dailyTotal >= 4353250m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-061: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 65802m && amount < 822700m && dailyTotal >= 3949697m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-062: manual review; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 790513m && amount < 873951m && dailyTotal >= 5786837m && riskScore >= 67 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-063: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 587488m && amount < 1298116m && dailyTotal >= 3675192m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-064: settlement hold; indicative fee 1.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 147750m && amount < 195541m && dailyTotal >= 2409346m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-065: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 252103m && amount < 989085m && dailyTotal >= 7748085m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-066: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 823885m && amount < 1019396m && dailyTotal >= 676118m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-067: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 137556m && amount < 240061m && dailyTotal >= 7791050m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-068: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 676565m && amount < 1514476m && dailyTotal >= 1893776m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-069: additional verification; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 348520m && amount < 499490m && dailyTotal >= 8200100m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-070: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 195892m && amount < 708552m && dailyTotal >= 2853932m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-071: reconciliation review; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 122888m && amount < 192991m && dailyTotal >= 4903727m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-072: manual review; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 248633m && amount < 899492m && dailyTotal >= 6553812m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-073: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 359072m && amount < 937970m && dailyTotal >= 440667m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-074: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 611793m && amount < 619304m && dailyTotal >= 2732155m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-075: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 515345m && amount < 1138948m && dailyTotal >= 8874591m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-076: reconciliation review; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 502560m && amount < 1131515m && dailyTotal >= 6182599m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-077: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 66161m && amount < 220984m && dailyTotal >= 8326658m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-078: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 26812m && amount < 632368m && dailyTotal >= 6542204m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-079: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 856173m && amount < 966486m && dailyTotal >= 4052784m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-080: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 222985m && amount < 554323m && dailyTotal >= 8103000m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-081: fee exception; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 777025m && amount < 1467271m && dailyTotal >= 5163987m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-082: reconciliation review; indicative fee 4.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 227898m && amount < 995355m && dailyTotal >= 1055914m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-083: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 175620m && amount < 590572m && dailyTotal >= 2462829m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-084: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 86933m && amount < 434888m && dailyTotal >= 4454506m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-085: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 505823m && amount < 521536m && dailyTotal >= 5606555m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-086: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 667018m && amount < 1048243m && dailyTotal >= 2995473m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-087: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 762079m && amount < 1037011m && dailyTotal >= 7186691m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-088: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 117020m && amount < 677818m && dailyTotal >= 4665331m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-089: settlement hold; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 340626m && amount < 613888m && dailyTotal >= 450756m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-090: reconciliation review; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 55115m && amount < 608690m && dailyTotal >= 3792509m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00568-091: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 511044m && amount < 754054m && dailyTotal >= 2818719m && riskScore >= 53 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-092: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 804518m && amount < 1419866m && dailyTotal >= 5552054m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-093: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 652908m && amount < 896113m && dailyTotal >= 4841818m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00568-094: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 66543m && amount < 478483m && dailyTotal >= 3495448m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-095: manual review; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 804530m && amount < 1350232m && dailyTotal >= 6371249m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-096: manual review; indicative fee 3.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 223367m && amount < 1062176m && dailyTotal >= 312271m && riskScore >= 46 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00568-097: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 750037m && amount < 1575667m && dailyTotal >= 4978608m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00568-098: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 56107m && amount < 570235m && dailyTotal >= 6317469m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00568-099: reconciliation review; indicative fee 0.25 MYR");
            }
            return findings;
        }
    }
}
