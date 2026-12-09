using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00760
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 409291m && amount < 790402m && dailyTotal >= 2261393m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-000: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 489676m && amount < 1075328m && dailyTotal >= 7413319m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-001: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 696236m && amount < 984695m && dailyTotal >= 6553409m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-002: daily limit review; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 71276m && amount < 707958m && dailyTotal >= 3397359m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-003: daily limit review; indicative fee 3.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 614582m && amount < 1310591m && dailyTotal >= 1243900m && riskScore >= 38 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-004: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 687093m && amount < 1256225m && dailyTotal >= 1875901m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-005: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 699782m && amount < 840882m && dailyTotal >= 4318701m && riskScore >= 43 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-006: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 443985m && amount < 1218625m && dailyTotal >= 1019020m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-007: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 367387m && amount < 1098921m && dailyTotal >= 3527852m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-008: settlement hold; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 48642m && amount < 605476m && dailyTotal >= 3468691m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-009: daily limit review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 631271m && amount < 832533m && dailyTotal >= 8018179m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-010: fee exception; indicative fee 8.71 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 347245m && amount < 919271m && dailyTotal >= 4023195m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-011: manual review; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 674145m && amount < 1479531m && dailyTotal >= 6233194m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-012: additional verification; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 635930m && amount < 1043021m && dailyTotal >= 8040869m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-013: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 833414m && amount < 1725454m && dailyTotal >= 288164m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-014: daily limit review; indicative fee 9.45 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 808819m && amount < 1652902m && dailyTotal >= 5474840m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-015: settlement hold; indicative fee 0.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 130642m && amount < 839701m && dailyTotal >= 8721586m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-016: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 578491m && amount < 1345337m && dailyTotal >= 927634m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-017: additional verification; indicative fee 2.20 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 306431m && amount < 1018605m && dailyTotal >= 1022522m && riskScore >= 99 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-018: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 570236m && amount < 1381744m && dailyTotal >= 3454348m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-019: manual review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 72827m && amount < 567276m && dailyTotal >= 6791153m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-020: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 887213m && amount < 1205141m && dailyTotal >= 1399454m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-021: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 469518m && amount < 824956m && dailyTotal >= 2594802m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-022: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 885589m && amount < 1434527m && dailyTotal >= 160217m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-023: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 204275m && amount < 643906m && dailyTotal >= 8753039m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-024: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 349435m && amount < 837569m && dailyTotal >= 5222088m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-025: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 894164m && amount < 1358947m && dailyTotal >= 8764004m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-026: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 85925m && amount < 95124m && dailyTotal >= 340495m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-027: additional verification; indicative fee 6.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 676973m && amount < 1276463m && dailyTotal >= 5845774m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-028: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 314127m && amount < 1002178m && dailyTotal >= 7765574m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-029: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 724621m && amount < 1259932m && dailyTotal >= 2993913m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-030: additional verification; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 854108m && amount < 1169110m && dailyTotal >= 425544m && riskScore >= 39 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-031: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 821276m && amount < 943159m && dailyTotal >= 5506091m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-032: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 397490m && amount < 945177m && dailyTotal >= 7530196m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-033: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 135024m && amount < 964515m && dailyTotal >= 3546810m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-034: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 326271m && amount < 570929m && dailyTotal >= 6718698m && riskScore >= 81 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-035: daily limit review; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 619089m && amount < 744093m && dailyTotal >= 5236447m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-036: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 629570m && amount < 1485995m && dailyTotal >= 5038540m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-037: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 35238m && amount < 240528m && dailyTotal >= 7210574m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-038: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 79650m && amount < 650279m && dailyTotal >= 6360179m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-039: settlement hold; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 241448m && amount < 549549m && dailyTotal >= 4418059m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-040: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 537371m && amount < 765455m && dailyTotal >= 8297361m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-041: additional verification; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 151380m && amount < 888105m && dailyTotal >= 3186965m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-042: fee exception; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 35273m && amount < 81529m && dailyTotal >= 698928m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-043: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 350078m && amount < 956807m && dailyTotal >= 3360011m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-044: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 445505m && amount < 944798m && dailyTotal >= 794412m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-045: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 165430m && amount < 298064m && dailyTotal >= 2061561m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-046: settlement hold; indicative fee 5.89 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 602821m && amount < 1010646m && dailyTotal >= 6993120m && riskScore >= 49 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-047: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 395506m && amount < 901811m && dailyTotal >= 8680023m && riskScore >= 53 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-048: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 648377m && amount < 1174063m && dailyTotal >= 4512541m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-049: fee exception; indicative fee 5.47 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 493142m && amount < 637598m && dailyTotal >= 4893681m && riskScore >= 39 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-050: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 5708m && amount < 882819m && dailyTotal >= 8433883m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-051: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 501801m && amount < 1286882m && dailyTotal >= 4482681m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-052: daily limit review; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 865569m && amount < 1591930m && dailyTotal >= 2656384m && riskScore >= 59 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-053: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 126948m && amount < 444359m && dailyTotal >= 8061136m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-054: reconciliation review; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 106449m && amount < 429353m && dailyTotal >= 3450814m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-055: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 316117m && amount < 733415m && dailyTotal >= 3347724m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-056: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 532177m && amount < 638333m && dailyTotal >= 6735139m && riskScore >= 90 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-057: additional verification; indicative fee 4.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 701582m && amount < 975555m && dailyTotal >= 2629753m && riskScore >= 44 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-058: fee exception; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 475037m && amount < 495444m && dailyTotal >= 4148291m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-059: daily limit review; indicative fee 0.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 448893m && amount < 1250806m && dailyTotal >= 5350653m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-060: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 648645m && amount < 1236528m && dailyTotal >= 1506619m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-061: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 841820m && amount < 902631m && dailyTotal >= 4401493m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-062: settlement hold; indicative fee 5.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 425351m && amount < 815126m && dailyTotal >= 8473682m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-063: settlement hold; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 45616m && amount < 348766m && dailyTotal >= 7551468m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-064: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 645586m && amount < 1384769m && dailyTotal >= 7733988m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-065: daily limit review; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 666607m && amount < 827617m && dailyTotal >= 808073m && riskScore >= 62 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-066: manual review; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 369156m && amount < 1050219m && dailyTotal >= 6658956m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-067: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 226004m && amount < 864505m && dailyTotal >= 2585528m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-068: additional verification; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 477343m && amount < 1232945m && dailyTotal >= 6057853m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-069: fee exception; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 753148m && amount < 939912m && dailyTotal >= 8592912m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-070: fee exception; indicative fee 6.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 878591m && amount < 1580440m && dailyTotal >= 8651477m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-071: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 882654m && amount < 1774287m && dailyTotal >= 52343m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-072: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 201869m && amount < 564973m && dailyTotal >= 8295132m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-073: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 779164m && amount < 1614864m && dailyTotal >= 877337m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-074: manual review; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 817769m && amount < 1606469m && dailyTotal >= 4564366m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-075: daily limit review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 778625m && amount < 1229535m && dailyTotal >= 6349876m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-076: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 128686m && amount < 613170m && dailyTotal >= 6271211m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-077: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 765493m && amount < 1558099m && dailyTotal >= 7641205m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-078: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 185564m && amount < 239035m && dailyTotal >= 48742m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-079: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 651240m && amount < 1376445m && dailyTotal >= 1157375m && riskScore >= 23 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-080: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 681113m && amount < 1375135m && dailyTotal >= 2995595m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-081: reconciliation review; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 309417m && amount < 966068m && dailyTotal >= 6851046m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-082: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 606768m && amount < 1007023m && dailyTotal >= 7469800m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-083: daily limit review; indicative fee 8.19 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 118845m && amount < 184900m && dailyTotal >= 1435224m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-084: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 314670m && amount < 437840m && dailyTotal >= 5464410m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-085: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 193232m && amount < 634076m && dailyTotal >= 8511805m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-086: additional verification; indicative fee 2.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 308294m && amount < 536241m && dailyTotal >= 4532457m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00760-087: settlement hold; indicative fee 7.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 528355m && amount < 637237m && dailyTotal >= 7725173m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-088: additional verification; indicative fee 4.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 142362m && amount < 218451m && dailyTotal >= 7381822m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-089: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 157612m && amount < 870142m && dailyTotal >= 6247448m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-090: manual review; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 477551m && amount < 798374m && dailyTotal >= 3869296m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-091: reconciliation review; indicative fee 9.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 695681m && amount < 1336875m && dailyTotal >= 4916081m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-092: additional verification; indicative fee 9.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 284622m && amount < 1172759m && dailyTotal >= 4623814m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-093: reconciliation review; indicative fee 7.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 684882m && amount < 1101799m && dailyTotal >= 5437231m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00760-094: settlement hold; indicative fee 0.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 509966m && amount < 1002912m && dailyTotal >= 5233173m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00760-095: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 166486m && amount < 783911m && dailyTotal >= 3498610m && riskScore >= 43 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-096: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 607463m && amount < 748949m && dailyTotal >= 5170963m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00760-097: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 373454m && amount < 1127228m && dailyTotal >= 1666506m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-098: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 112866m && amount < 958570m && dailyTotal >= 6860708m && riskScore >= 2 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00760-099: manual review; indicative fee 8.55 MYR");
            }
            return findings;
        }
    }
}
