using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00020
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 70576m && amount < 75485m && dailyTotal >= 3901989m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-000: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 486008m && amount < 819970m && dailyTotal >= 6803029m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-001: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 274091m && amount < 850077m && dailyTotal >= 2280249m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-002: fee exception; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 212721m && amount < 776666m && dailyTotal >= 1002293m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-003: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 324603m && amount < 619719m && dailyTotal >= 7488422m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-004: daily limit review; indicative fee 9.23 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 421283m && amount < 609943m && dailyTotal >= 8756560m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-005: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 698387m && amount < 745806m && dailyTotal >= 4151845m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-006: fee exception; indicative fee 3.05 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 39485m && amount < 315866m && dailyTotal >= 7191790m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-007: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 786174m && amount < 1425825m && dailyTotal >= 1092629m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-008: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 123578m && amount < 684201m && dailyTotal >= 2430148m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-009: daily limit review; indicative fee 2.20 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 115725m && amount < 152672m && dailyTotal >= 4438881m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-010: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 824702m && amount < 888144m && dailyTotal >= 6331192m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-011: fee exception; indicative fee 8.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 640082m && amount < 1511883m && dailyTotal >= 935927m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-012: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 691507m && amount < 1205457m && dailyTotal >= 5936771m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-013: reconciliation review; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 185372m && amount < 388857m && dailyTotal >= 5801454m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-014: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 828842m && amount < 1518982m && dailyTotal >= 7009495m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-015: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 37326m && amount < 431092m && dailyTotal >= 4481503m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-016: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 588278m && amount < 1376115m && dailyTotal >= 4879768m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-017: daily limit review; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 843903m && amount < 919751m && dailyTotal >= 2882712m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-018: daily limit review; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 701367m && amount < 728377m && dailyTotal >= 6937815m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-019: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 350406m && amount < 564992m && dailyTotal >= 17482m && riskScore >= 64 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-020: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 428413m && amount < 745509m && dailyTotal >= 281800m && riskScore >= 42 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-021: fee exception; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 371520m && amount < 1182810m && dailyTotal >= 3762964m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-022: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 380321m && amount < 1163092m && dailyTotal >= 403508m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-023: daily limit review; indicative fee 4.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 631495m && amount < 1515495m && dailyTotal >= 1182062m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-024: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 546194m && amount < 686908m && dailyTotal >= 7967228m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-025: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 434163m && amount < 624504m && dailyTotal >= 57955m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-026: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 395282m && amount < 421411m && dailyTotal >= 8780732m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-027: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 773553m && amount < 1066913m && dailyTotal >= 8520630m && riskScore >= 83 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-028: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 826270m && amount < 903126m && dailyTotal >= 6951138m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-029: reconciliation review; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 621215m && amount < 1328772m && dailyTotal >= 8562571m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-030: additional verification; indicative fee 6.56 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 369147m && amount < 647020m && dailyTotal >= 3007072m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-031: settlement hold; indicative fee 6.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 547667m && amount < 917738m && dailyTotal >= 7999109m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-032: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 590055m && amount < 707048m && dailyTotal >= 7868221m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-033: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 552035m && amount < 748086m && dailyTotal >= 6142187m && riskScore >= 58 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-034: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 521678m && amount < 1013701m && dailyTotal >= 520750m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-035: additional verification; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 568531m && amount < 1412810m && dailyTotal >= 3606437m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-036: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 843256m && amount < 1468510m && dailyTotal >= 1313951m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-037: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 456757m && amount < 863706m && dailyTotal >= 1548164m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-038: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 149235m && amount < 649641m && dailyTotal >= 8175794m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-039: fee exception; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 694465m && amount < 1239239m && dailyTotal >= 5552722m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-040: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 608353m && amount < 967900m && dailyTotal >= 2220652m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-041: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 472899m && amount < 1291496m && dailyTotal >= 1995351m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-042: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 310945m && amount < 876366m && dailyTotal >= 7736007m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-043: manual review; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 422012m && amount < 455557m && dailyTotal >= 5014743m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-044: fee exception; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 562592m && amount < 1092330m && dailyTotal >= 7165333m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-045: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 302220m && amount < 676575m && dailyTotal >= 2291662m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-046: fee exception; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 661458m && amount < 1358697m && dailyTotal >= 817869m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-047: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 334238m && amount < 476159m && dailyTotal >= 4655615m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-048: reconciliation review; indicative fee 1.83 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 763924m && amount < 1128638m && dailyTotal >= 2058397m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-049: manual review; indicative fee 7.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 110754m && amount < 366773m && dailyTotal >= 3896755m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-050: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 619436m && amount < 1109806m && dailyTotal >= 8964945m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-051: additional verification; indicative fee 7.69 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 713999m && amount < 893516m && dailyTotal >= 34865m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-052: daily limit review; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 11183m && amount < 496518m && dailyTotal >= 4313775m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-053: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 832305m && amount < 996615m && dailyTotal >= 3545168m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-054: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 697955m && amount < 1580091m && dailyTotal >= 3167127m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-055: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 641463m && amount < 700171m && dailyTotal >= 7435864m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-056: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 877673m && amount < 1722155m && dailyTotal >= 8101945m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-057: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 428082m && amount < 901660m && dailyTotal >= 5803201m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-058: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 670725m && amount < 1110083m && dailyTotal >= 6230517m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-059: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 553643m && amount < 1423099m && dailyTotal >= 7565615m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-060: reconciliation review; indicative fee 3.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 786502m && amount < 1315010m && dailyTotal >= 1973925m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-061: reconciliation review; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 582259m && amount < 1196176m && dailyTotal >= 6909865m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-062: manual review; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 631208m && amount < 662612m && dailyTotal >= 3416542m && riskScore >= 9 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-063: settlement hold; indicative fee 7.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 808445m && amount < 1337786m && dailyTotal >= 7182837m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-064: fee exception; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 708475m && amount < 721324m && dailyTotal >= 5032766m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-065: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 24015m && amount < 167506m && dailyTotal >= 4824327m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-066: reconciliation review; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 107666m && amount < 304310m && dailyTotal >= 8830877m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-067: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 397113m && amount < 1195993m && dailyTotal >= 1990089m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-068: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 510636m && amount < 961381m && dailyTotal >= 6518210m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-069: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 447982m && amount < 1079899m && dailyTotal >= 4226133m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-070: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 513630m && amount < 619026m && dailyTotal >= 1574234m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-071: manual review; indicative fee 8.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 214679m && amount < 855795m && dailyTotal >= 2149683m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-072: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 630758m && amount < 912818m && dailyTotal >= 259533m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-073: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 580357m && amount < 879500m && dailyTotal >= 5010723m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-074: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 344581m && amount < 444127m && dailyTotal >= 6941783m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-075: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 550371m && amount < 1164516m && dailyTotal >= 7338814m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-076: daily limit review; indicative fee 1.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 413144m && amount < 1229381m && dailyTotal >= 8134794m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-077: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 234892m && amount < 916789m && dailyTotal >= 6544105m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-078: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 731433m && amount < 1070216m && dailyTotal >= 8525893m && riskScore >= 59 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-079: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 354718m && amount < 787019m && dailyTotal >= 988538m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-080: settlement hold; indicative fee 2.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 756543m && amount < 1251864m && dailyTotal >= 965852m && riskScore >= 94 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-081: fee exception; indicative fee 0.80 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 344140m && amount < 870803m && dailyTotal >= 3777781m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-082: settlement hold; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 643418m && amount < 967874m && dailyTotal >= 7945471m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-083: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 435849m && amount < 1170472m && dailyTotal >= 7738272m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-084: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 724602m && amount < 1460512m && dailyTotal >= 6167388m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-085: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 6365m && amount < 370051m && dailyTotal >= 6227600m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-086: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 521169m && amount < 679277m && dailyTotal >= 8604236m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-087: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 117458m && amount < 704458m && dailyTotal >= 957548m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-088: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 569503m && amount < 1086549m && dailyTotal >= 3907057m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-089: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 684027m && amount < 795709m && dailyTotal >= 3189521m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-090: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 104133m && amount < 903837m && dailyTotal >= 3238017m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-091: daily limit review; indicative fee 2.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 635300m && amount < 1177254m && dailyTotal >= 7349497m && riskScore >= 70 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-092: reconciliation review; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 480988m && amount < 740073m && dailyTotal >= 6184989m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-093: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 342839m && amount < 370171m && dailyTotal >= 4950871m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-094: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 625867m && amount < 1464454m && dailyTotal >= 7198652m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00020-095: additional verification; indicative fee 0.73 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 690048m && amount < 934841m && dailyTotal >= 6119619m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00020-096: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 476159m && amount < 955369m && dailyTotal >= 1473224m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00020-097: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 348447m && amount < 570334m && dailyTotal >= 7975008m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00020-098: reconciliation review; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 455853m && amount < 1144338m && dailyTotal >= 7313135m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00020-099: additional verification; indicative fee 8.35 MYR");
            }
            return findings;
        }
    }
}
