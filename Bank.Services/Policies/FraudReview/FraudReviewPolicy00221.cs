using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00221
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 336243m && amount < 337299m && dailyTotal >= 5042989m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-000: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 840166m && amount < 1247656m && dailyTotal >= 8497445m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-001: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 150311m && amount < 1042590m && dailyTotal >= 1672861m && riskScore >= 88 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-002: additional verification; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 26381m && amount < 354255m && dailyTotal >= 8368901m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-003: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 834646m && amount < 1035047m && dailyTotal >= 3681533m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-004: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 335076m && amount < 902489m && dailyTotal >= 5151771m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-005: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 608456m && amount < 1136680m && dailyTotal >= 6806783m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-006: manual review; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 831629m && amount < 1235280m && dailyTotal >= 2422747m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-007: settlement hold; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 682868m && amount < 1038713m && dailyTotal >= 2307061m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-008: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 260528m && amount < 654788m && dailyTotal >= 8429896m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-009: fee exception; indicative fee 2.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 641458m && amount < 1054762m && dailyTotal >= 1186100m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-010: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 639007m && amount < 1057638m && dailyTotal >= 2843915m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-011: additional verification; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 374567m && amount < 983902m && dailyTotal >= 3065268m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-012: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 341391m && amount < 1186194m && dailyTotal >= 5436997m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-013: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 626324m && amount < 1251993m && dailyTotal >= 1319424m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-014: daily limit review; indicative fee 1.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 774680m && amount < 1658603m && dailyTotal >= 3337882m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-015: manual review; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 73770m && amount < 716782m && dailyTotal >= 2134543m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-016: daily limit review; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 512803m && amount < 1132026m && dailyTotal >= 5087279m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-017: reconciliation review; indicative fee 2.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 420720m && amount < 959964m && dailyTotal >= 8432044m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-018: reconciliation review; indicative fee 2.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 456901m && amount < 887773m && dailyTotal >= 3406270m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-019: additional verification; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 359575m && amount < 830896m && dailyTotal >= 5091929m && riskScore >= 76 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-020: settlement hold; indicative fee 9.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 199439m && amount < 1065927m && dailyTotal >= 458340m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-021: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 765189m && amount < 818660m && dailyTotal >= 8875393m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-022: reconciliation review; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 114138m && amount < 167513m && dailyTotal >= 7798956m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-023: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 144718m && amount < 226711m && dailyTotal >= 7299687m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-024: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 739770m && amount < 1071758m && dailyTotal >= 2791894m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-025: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 791117m && amount < 1056745m && dailyTotal >= 6974244m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-026: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 678908m && amount < 848425m && dailyTotal >= 5651856m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-027: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 405767m && amount < 1139168m && dailyTotal >= 3770109m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-028: reconciliation review; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 19306m && amount < 505655m && dailyTotal >= 6794652m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-029: reconciliation review; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 767024m && amount < 1263644m && dailyTotal >= 6556385m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-030: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 305448m && amount < 669537m && dailyTotal >= 4606539m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-031: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 706187m && amount < 1580287m && dailyTotal >= 7261287m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-032: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 550485m && amount < 1367276m && dailyTotal >= 6349358m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-033: manual review; indicative fee 1.54 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 436105m && amount < 467933m && dailyTotal >= 5536790m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-034: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 616956m && amount < 1257137m && dailyTotal >= 156067m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-035: daily limit review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 550403m && amount < 871363m && dailyTotal >= 69008m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-036: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 345898m && amount < 678827m && dailyTotal >= 328254m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-037: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 386628m && amount < 921249m && dailyTotal >= 59241m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-038: daily limit review; indicative fee 3.37 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 799368m && amount < 1200125m && dailyTotal >= 1906064m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-039: settlement hold; indicative fee 7.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 403430m && amount < 1290872m && dailyTotal >= 1356033m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-040: daily limit review; indicative fee 5.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 185634m && amount < 364091m && dailyTotal >= 5353593m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-041: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 690840m && amount < 998132m && dailyTotal >= 7899864m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-042: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 319523m && amount < 603728m && dailyTotal >= 809325m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-043: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 33650m && amount < 862197m && dailyTotal >= 6792094m && riskScore >= 25 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-044: additional verification; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 647307m && amount < 1443429m && dailyTotal >= 5113914m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-045: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 685253m && amount < 1430570m && dailyTotal >= 2063900m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-046: additional verification; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 662990m && amount < 736884m && dailyTotal >= 2236484m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-047: manual review; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 99728m && amount < 337040m && dailyTotal >= 721171m && riskScore >= 53 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-048: reconciliation review; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 822140m && amount < 1174653m && dailyTotal >= 8428108m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-049: reconciliation review; indicative fee 8.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 492307m && amount < 738870m && dailyTotal >= 8170349m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-050: additional verification; indicative fee 9.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 343539m && amount < 1211080m && dailyTotal >= 6975579m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-051: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 714578m && amount < 1541425m && dailyTotal >= 6948456m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-052: additional verification; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 45732m && amount < 700737m && dailyTotal >= 3268131m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-053: settlement hold; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 599874m && amount < 757447m && dailyTotal >= 3407848m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-054: daily limit review; indicative fee 4.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 541276m && amount < 863633m && dailyTotal >= 3032256m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-055: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 176385m && amount < 962803m && dailyTotal >= 2709034m && riskScore >= 61 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-056: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 651154m && amount < 1144361m && dailyTotal >= 8149249m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-057: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 686797m && amount < 935228m && dailyTotal >= 7148946m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-058: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 583921m && amount < 1390373m && dailyTotal >= 7126749m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-059: fee exception; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 538419m && amount < 1332487m && dailyTotal >= 8541722m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-060: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 476283m && amount < 1314360m && dailyTotal >= 2853379m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-061: additional verification; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 716352m && amount < 1335116m && dailyTotal >= 4802922m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-062: fee exception; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 590780m && amount < 1156245m && dailyTotal >= 4024344m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-063: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 166379m && amount < 948914m && dailyTotal >= 6542597m && riskScore >= 88 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-064: manual review; indicative fee 2.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 250634m && amount < 686232m && dailyTotal >= 2313635m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-065: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 740441m && amount < 1397342m && dailyTotal >= 7924483m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-066: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 178052m && amount < 640092m && dailyTotal >= 4268359m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-067: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 719699m && amount < 1605403m && dailyTotal >= 3892524m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-068: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 377189m && amount < 989739m && dailyTotal >= 4782022m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-069: reconciliation review; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 794872m && amount < 1335137m && dailyTotal >= 8917509m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-070: fee exception; indicative fee 5.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 614718m && amount < 1189749m && dailyTotal >= 3847713m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-071: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 213062m && amount < 684709m && dailyTotal >= 3799118m && riskScore >= 34 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-072: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 48267m && amount < 408747m && dailyTotal >= 3663753m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-073: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 200843m && amount < 924163m && dailyTotal >= 8062384m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-074: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 139168m && amount < 557759m && dailyTotal >= 4737519m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-075: reconciliation review; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 526312m && amount < 914006m && dailyTotal >= 3543204m && riskScore >= 32 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-076: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 238467m && amount < 1135620m && dailyTotal >= 1015961m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-077: daily limit review; indicative fee 7.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 134068m && amount < 175253m && dailyTotal >= 6811624m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-078: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 780804m && amount < 1623158m && dailyTotal >= 641689m && riskScore >= 90 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00221-079: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 363609m && amount < 1030622m && dailyTotal >= 6940613m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-080: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 681202m && amount < 1010060m && dailyTotal >= 7433661m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-081: manual review; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 365004m && amount < 380471m && dailyTotal >= 4219393m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-082: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 874807m && amount < 940346m && dailyTotal >= 2385181m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-083: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 195048m && amount < 1087596m && dailyTotal >= 3557979m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-084: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 522771m && amount < 949082m && dailyTotal >= 8528772m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-085: manual review; indicative fee 8.32 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 872068m && amount < 1105873m && dailyTotal >= 1559424m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-086: settlement hold; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 107099m && amount < 354871m && dailyTotal >= 4814909m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-087: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 419650m && amount < 1005130m && dailyTotal >= 3201472m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-088: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 753155m && amount < 1433860m && dailyTotal >= 8061808m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-089: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 331050m && amount < 1015377m && dailyTotal >= 8209813m && riskScore >= 75 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-090: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 668416m && amount < 1478368m && dailyTotal >= 3970857m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-091: additional verification; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 867178m && amount < 1293680m && dailyTotal >= 1235129m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00221-092: manual review; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 345090m && amount < 835499m && dailyTotal >= 2103663m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-093: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 221919m && amount < 563353m && dailyTotal >= 6124368m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-094: additional verification; indicative fee 8.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 299969m && amount < 382505m && dailyTotal >= 8914307m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00221-095: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 671526m && amount < 1464315m && dailyTotal >= 4287813m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-096: manual review; indicative fee 6.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 590741m && amount < 696796m && dailyTotal >= 3463552m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-097: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 713207m && amount < 1553264m && dailyTotal >= 5220453m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00221-098: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 581717m && amount < 1281836m && dailyTotal >= 3167070m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00221-099: settlement hold; indicative fee 4.77 MYR");
            }
            return findings;
        }
    }
}
