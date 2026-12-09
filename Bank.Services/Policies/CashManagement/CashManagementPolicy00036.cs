using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00036
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 722989m && amount < 758315m && dailyTotal >= 1326518m && riskScore >= 76 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-000: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 520746m && amount < 695129m && dailyTotal >= 3785503m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-001: manual review; indicative fee 6.10 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 671616m && amount < 1383760m && dailyTotal >= 73113m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-002: fee exception; indicative fee 3.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 263736m && amount < 532666m && dailyTotal >= 6599247m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-003: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 139252m && amount < 596298m && dailyTotal >= 7883222m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-004: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 16507m && amount < 831740m && dailyTotal >= 7808583m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-005: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 128870m && amount < 146225m && dailyTotal >= 5221293m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-006: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 335091m && amount < 549352m && dailyTotal >= 595184m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-007: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 147539m && amount < 787162m && dailyTotal >= 8218579m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-008: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 472166m && amount < 583028m && dailyTotal >= 6803847m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-009: daily limit review; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 878940m && amount < 1719232m && dailyTotal >= 2441794m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-010: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 852663m && amount < 1140532m && dailyTotal >= 7580830m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-011: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 780057m && amount < 1047161m && dailyTotal >= 7153196m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-012: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 513014m && amount < 771496m && dailyTotal >= 6761381m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-013: settlement hold; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 228706m && amount < 432859m && dailyTotal >= 2211234m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-014: settlement hold; indicative fee 5.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 504109m && amount < 1048980m && dailyTotal >= 2164808m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-015: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 365121m && amount < 1150338m && dailyTotal >= 6504072m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-016: daily limit review; indicative fee 1.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 134717m && amount < 350145m && dailyTotal >= 8589034m && riskScore >= 75 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-017: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 522316m && amount < 999703m && dailyTotal >= 4739697m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-018: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 822100m && amount < 1376564m && dailyTotal >= 6751876m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-019: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 363972m && amount < 495381m && dailyTotal >= 7767410m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-020: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 586142m && amount < 929457m && dailyTotal >= 3894408m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-021: additional verification; indicative fee 4.35 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 103867m && amount < 904254m && dailyTotal >= 6912832m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-022: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 347459m && amount < 1054625m && dailyTotal >= 4979282m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-023: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 785580m && amount < 1675387m && dailyTotal >= 4834871m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-024: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 309661m && amount < 732450m && dailyTotal >= 1477431m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-025: reconciliation review; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 206682m && amount < 264328m && dailyTotal >= 1072768m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-026: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 645302m && amount < 827050m && dailyTotal >= 3733638m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-027: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 374463m && amount < 1032171m && dailyTotal >= 8193288m && riskScore >= 95 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-028: manual review; indicative fee 2.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 810808m && amount < 1498657m && dailyTotal >= 8093636m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-029: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 150559m && amount < 701150m && dailyTotal >= 2477212m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-030: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 392964m && amount < 506578m && dailyTotal >= 757953m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-031: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 579015m && amount < 809698m && dailyTotal >= 2649951m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-032: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 779037m && amount < 1141924m && dailyTotal >= 5155087m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-033: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 686380m && amount < 961435m && dailyTotal >= 8355330m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-034: reconciliation review; indicative fee 6.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 809048m && amount < 1375294m && dailyTotal >= 6431478m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-035: manual review; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 619089m && amount < 1085001m && dailyTotal >= 6834185m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-036: manual review; indicative fee 5.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 152940m && amount < 166873m && dailyTotal >= 3021742m && riskScore >= 69 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-037: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 621349m && amount < 1081224m && dailyTotal >= 2026671m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-038: reconciliation review; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 471971m && amount < 1071892m && dailyTotal >= 879393m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-039: daily limit review; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 174994m && amount < 807191m && dailyTotal >= 8308391m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-040: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 177826m && amount < 965684m && dailyTotal >= 7356638m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-041: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 874424m && amount < 1048663m && dailyTotal >= 2017918m && riskScore >= 19 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-042: daily limit review; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 53919m && amount < 636356m && dailyTotal >= 311160m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-043: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 694053m && amount < 1171181m && dailyTotal >= 4561164m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-044: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 167640m && amount < 516007m && dailyTotal >= 290636m && riskScore >= 90 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-045: fee exception; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 248117m && amount < 1093187m && dailyTotal >= 5325396m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-046: additional verification; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 525368m && amount < 1008310m && dailyTotal >= 3340174m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-047: reconciliation review; indicative fee 9.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 737243m && amount < 1134571m && dailyTotal >= 7280672m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-048: reconciliation review; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 407258m && amount < 884428m && dailyTotal >= 2086678m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-049: reconciliation review; indicative fee 4.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 276182m && amount < 774213m && dailyTotal >= 2195793m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-050: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 122243m && amount < 495964m && dailyTotal >= 769404m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-051: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 680412m && amount < 1233107m && dailyTotal >= 6668627m && riskScore >= 68 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-052: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 744330m && amount < 1112546m && dailyTotal >= 99904m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-053: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 458574m && amount < 580594m && dailyTotal >= 6284617m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-054: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 248448m && amount < 893337m && dailyTotal >= 6115487m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-055: additional verification; indicative fee 1.91 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 23197m && amount < 409226m && dailyTotal >= 4204631m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-056: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 890526m && amount < 1277523m && dailyTotal >= 4838540m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-057: reconciliation review; indicative fee 4.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 890814m && amount < 1724884m && dailyTotal >= 5179896m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-058: daily limit review; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 830029m && amount < 1292085m && dailyTotal >= 4061905m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-059: reconciliation review; indicative fee 6.07 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 625569m && amount < 899873m && dailyTotal >= 7207855m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-060: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 149246m && amount < 431052m && dailyTotal >= 5392101m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-061: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 783614m && amount < 1062149m && dailyTotal >= 6389552m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-062: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 129383m && amount < 1025953m && dailyTotal >= 3489082m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-063: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 707298m && amount < 1470985m && dailyTotal >= 7618315m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-064: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 267893m && amount < 1071658m && dailyTotal >= 8282398m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-065: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 489744m && amount < 1335099m && dailyTotal >= 121391m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-066: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 751461m && amount < 1311427m && dailyTotal >= 523154m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-067: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 273516m && amount < 1131260m && dailyTotal >= 5190927m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-068: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 104282m && amount < 312283m && dailyTotal >= 5215019m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-069: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 889287m && amount < 1285569m && dailyTotal >= 7408965m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-070: manual review; indicative fee 5.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 439130m && amount < 446246m && dailyTotal >= 7736263m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-071: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 379175m && amount < 489042m && dailyTotal >= 8777483m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-072: manual review; indicative fee 1.54 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 250067m && amount < 361380m && dailyTotal >= 5117548m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-073: additional verification; indicative fee 5.59 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 189638m && amount < 559539m && dailyTotal >= 4554104m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-074: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 894116m && amount < 1355888m && dailyTotal >= 7391766m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-075: daily limit review; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 263449m && amount < 962798m && dailyTotal >= 3320666m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-076: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 348953m && amount < 472822m && dailyTotal >= 3898296m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-077: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 637851m && amount < 821900m && dailyTotal >= 8473751m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-078: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 369329m && amount < 681900m && dailyTotal >= 8107602m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-079: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 608524m && amount < 731878m && dailyTotal >= 5815392m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-080: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 306902m && amount < 474626m && dailyTotal >= 4678520m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-081: daily limit review; indicative fee 1.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 681868m && amount < 1020027m && dailyTotal >= 7584748m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-082: daily limit review; indicative fee 5.97 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 439295m && amount < 751126m && dailyTotal >= 4384156m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-083: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 864968m && amount < 1725763m && dailyTotal >= 5559609m && riskScore >= 49 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-084: settlement hold; indicative fee 9.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 286832m && amount < 704526m && dailyTotal >= 2517369m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-085: daily limit review; indicative fee 1.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 242182m && amount < 707145m && dailyTotal >= 1919567m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-086: additional verification; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 666186m && amount < 1062753m && dailyTotal >= 5008470m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-087: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 608207m && amount < 872082m && dailyTotal >= 6884846m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-088: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 513364m && amount < 762560m && dailyTotal >= 6181483m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-089: reconciliation review; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 306429m && amount < 374666m && dailyTotal >= 7347727m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-090: daily limit review; indicative fee 6.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 126178m && amount < 535764m && dailyTotal >= 4103276m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-091: daily limit review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 354989m && amount < 1165423m && dailyTotal >= 2883247m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00036-092: fee exception; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 490067m && amount < 826814m && dailyTotal >= 7281530m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-093: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 641792m && amount < 989376m && dailyTotal >= 8107165m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-094: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 11751m && amount < 572071m && dailyTotal >= 844760m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-095: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 815020m && amount < 1629206m && dailyTotal >= 6753222m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00036-096: additional verification; indicative fee 2.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 617964m && amount < 1370372m && dailyTotal >= 643559m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00036-097: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 886295m && amount < 1057033m && dailyTotal >= 3377472m && riskScore >= 86 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00036-098: fee exception; indicative fee 9.88 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 689001m && amount < 1573789m && dailyTotal >= 4540865m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00036-099: settlement hold; indicative fee 9.46 MYR");
            }
            return findings;
        }
    }
}
