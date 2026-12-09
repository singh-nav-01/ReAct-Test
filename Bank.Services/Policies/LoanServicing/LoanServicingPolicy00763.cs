using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00763
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 86923m && amount < 211592m && dailyTotal >= 5635957m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-000: manual review; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 702657m && amount < 1397752m && dailyTotal >= 3197686m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-001: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 324024m && amount < 1083403m && dailyTotal >= 200518m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-002: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 760646m && amount < 1635534m && dailyTotal >= 3813446m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-003: manual review; indicative fee 2.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 722849m && amount < 843691m && dailyTotal >= 5745884m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-004: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 405260m && amount < 1195524m && dailyTotal >= 396289m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-005: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 588268m && amount < 995666m && dailyTotal >= 2051109m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-006: settlement hold; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 631996m && amount < 1363166m && dailyTotal >= 3754607m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-007: manual review; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 553073m && amount < 798656m && dailyTotal >= 4553970m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-008: settlement hold; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 138115m && amount < 627111m && dailyTotal >= 3020006m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-009: settlement hold; indicative fee 2.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 826065m && amount < 1682139m && dailyTotal >= 3952135m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-010: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 305201m && amount < 456695m && dailyTotal >= 4291910m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-011: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 16334m && amount < 388755m && dailyTotal >= 985230m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-012: fee exception; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 362997m && amount < 1030798m && dailyTotal >= 8649136m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-013: manual review; indicative fee 1.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 46512m && amount < 732296m && dailyTotal >= 455459m && riskScore >= 97 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-014: additional verification; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 95946m && amount < 526251m && dailyTotal >= 6918119m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-015: additional verification; indicative fee 6.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 739102m && amount < 807567m && dailyTotal >= 8203865m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-016: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 716715m && amount < 1609415m && dailyTotal >= 4790234m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-017: daily limit review; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 613272m && amount < 1208539m && dailyTotal >= 4452892m && riskScore >= 78 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-018: daily limit review; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 774514m && amount < 1321016m && dailyTotal >= 4941994m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-019: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 414935m && amount < 581498m && dailyTotal >= 4237150m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-020: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 101233m && amount < 157192m && dailyTotal >= 1932969m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-021: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 397861m && amount < 969089m && dailyTotal >= 6062781m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-022: fee exception; indicative fee 9.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 549502m && amount < 1223929m && dailyTotal >= 2602769m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-023: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 27478m && amount < 415849m && dailyTotal >= 288027m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-024: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 882355m && amount < 890205m && dailyTotal >= 3970487m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-025: reconciliation review; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 456809m && amount < 708146m && dailyTotal >= 4852474m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-026: daily limit review; indicative fee 5.75 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 770607m && amount < 1138811m && dailyTotal >= 7017337m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-027: manual review; indicative fee 1.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 214374m && amount < 575850m && dailyTotal >= 2113316m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-028: settlement hold; indicative fee 0.19 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 456484m && amount < 803248m && dailyTotal >= 4991110m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-029: settlement hold; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 371258m && amount < 870733m && dailyTotal >= 1346407m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-030: additional verification; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 671352m && amount < 1459702m && dailyTotal >= 1427597m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-031: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 29824m && amount < 925959m && dailyTotal >= 3481842m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-032: settlement hold; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 384795m && amount < 499796m && dailyTotal >= 2252553m && riskScore >= 90 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-033: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 371545m && amount < 558671m && dailyTotal >= 3485538m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-034: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 22017m && amount < 71314m && dailyTotal >= 6295739m && riskScore >= 56 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-035: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 397388m && amount < 1240492m && dailyTotal >= 4365203m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-036: additional verification; indicative fee 2.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 254032m && amount < 265654m && dailyTotal >= 7418989m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-037: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 816293m && amount < 1458989m && dailyTotal >= 5644084m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-038: fee exception; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 729320m && amount < 1033063m && dailyTotal >= 7695250m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-039: additional verification; indicative fee 1.63 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 41426m && amount < 207529m && dailyTotal >= 7160514m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-040: manual review; indicative fee 0.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 789859m && amount < 1435148m && dailyTotal >= 1543018m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-041: settlement hold; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 640667m && amount < 774694m && dailyTotal >= 1116411m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-042: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 493618m && amount < 1346109m && dailyTotal >= 2458877m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-043: fee exception; indicative fee 9.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 208152m && amount < 986465m && dailyTotal >= 2883316m && riskScore >= 69 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-044: daily limit review; indicative fee 6.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 87535m && amount < 522712m && dailyTotal >= 6814050m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-045: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 800314m && amount < 1230584m && dailyTotal >= 6873167m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-046: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 200739m && amount < 333662m && dailyTotal >= 878348m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-047: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 13856m && amount < 665931m && dailyTotal >= 5302972m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-048: daily limit review; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 262731m && amount < 401747m && dailyTotal >= 1420474m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-049: manual review; indicative fee 4.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 27172m && amount < 687694m && dailyTotal >= 7349082m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-050: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 323353m && amount < 707681m && dailyTotal >= 2863534m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-051: daily limit review; indicative fee 0.48 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 475231m && amount < 1116178m && dailyTotal >= 7676866m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-052: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 666030m && amount < 752336m && dailyTotal >= 1356626m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-053: manual review; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 334023m && amount < 640277m && dailyTotal >= 2716849m && riskScore >= 51 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-054: additional verification; indicative fee 8.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 865502m && amount < 1523600m && dailyTotal >= 436414m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-055: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 481607m && amount < 584025m && dailyTotal >= 6793051m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-056: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 194712m && amount < 743041m && dailyTotal >= 6798410m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-057: reconciliation review; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 475790m && amount < 1301340m && dailyTotal >= 1746746m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-058: settlement hold; indicative fee 2.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 831383m && amount < 1434005m && dailyTotal >= 488137m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-059: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 305612m && amount < 1007737m && dailyTotal >= 3719716m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-060: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 18883m && amount < 139283m && dailyTotal >= 6622735m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-061: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 803958m && amount < 836321m && dailyTotal >= 8586412m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-062: additional verification; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 787040m && amount < 1636084m && dailyTotal >= 8490098m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-063: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 228290m && amount < 757296m && dailyTotal >= 8745925m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-064: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 185131m && amount < 651485m && dailyTotal >= 7392233m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-065: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 227396m && amount < 271036m && dailyTotal >= 4385676m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-066: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 586800m && amount < 1170192m && dailyTotal >= 8937397m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-067: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 885827m && amount < 927291m && dailyTotal >= 4260860m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-068: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 311626m && amount < 366012m && dailyTotal >= 1126320m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-069: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 139987m && amount < 919125m && dailyTotal >= 5143542m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-070: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 402601m && amount < 560704m && dailyTotal >= 7388538m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-071: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 417163m && amount < 960076m && dailyTotal >= 2328597m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-072: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 210934m && amount < 470195m && dailyTotal >= 6192386m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-073: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 586600m && amount < 1320924m && dailyTotal >= 227444m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-074: settlement hold; indicative fee 0.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 466044m && amount < 1071941m && dailyTotal >= 904343m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-075: additional verification; indicative fee 5.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 782351m && amount < 1568345m && dailyTotal >= 6624754m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-076: settlement hold; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 319483m && amount < 715237m && dailyTotal >= 2411929m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-077: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 129103m && amount < 426761m && dailyTotal >= 664268m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-078: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 668932m && amount < 1517799m && dailyTotal >= 5230070m && riskScore >= 54 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-079: additional verification; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 394757m && amount < 409154m && dailyTotal >= 8690528m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-080: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 151924m && amount < 859833m && dailyTotal >= 253683m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-081: additional verification; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 300611m && amount < 574351m && dailyTotal >= 5732906m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-082: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 8584m && amount < 310518m && dailyTotal >= 2307156m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-083: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 402913m && amount < 988611m && dailyTotal >= 452911m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-084: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 292633m && amount < 523101m && dailyTotal >= 6250806m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-085: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 165377m && amount < 1060184m && dailyTotal >= 5066780m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00763-086: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 146562m && amount < 902256m && dailyTotal >= 4151411m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-087: additional verification; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 888218m && amount < 892674m && dailyTotal >= 5066662m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-088: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 639774m && amount < 1273236m && dailyTotal >= 1112553m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-089: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 320653m && amount < 392618m && dailyTotal >= 396268m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00763-090: additional verification; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 411271m && amount < 941009m && dailyTotal >= 8784150m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-091: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 882770m && amount < 993373m && dailyTotal >= 1623965m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-092: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 710194m && amount < 1350792m && dailyTotal >= 5073507m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-093: manual review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 611640m && amount < 1236059m && dailyTotal >= 4682281m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-094: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 16108m && amount < 579536m && dailyTotal >= 5873273m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00763-095: fee exception; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 185167m && amount < 355226m && dailyTotal >= 2168938m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-096: manual review; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 83543m && amount < 274103m && dailyTotal >= 2600569m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-097: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 53963m && amount < 355301m && dailyTotal >= 7149957m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00763-098: additional verification; indicative fee 0.77 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 822655m && amount < 1011404m && dailyTotal >= 1504884m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00763-099: manual review; indicative fee 5.57 MYR");
            }
            return findings;
        }
    }
}
