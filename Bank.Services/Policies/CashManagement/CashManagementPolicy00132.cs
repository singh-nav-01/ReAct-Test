using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00132
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 484654m && amount < 789715m && dailyTotal >= 7014813m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-000: reconciliation review; indicative fee 6.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 436371m && amount < 1279326m && dailyTotal >= 7083275m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-001: reconciliation review; indicative fee 0.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 165980m && amount < 680456m && dailyTotal >= 1506270m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-002: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 500689m && amount < 1010480m && dailyTotal >= 7782839m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-003: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 861148m && amount < 1746263m && dailyTotal >= 2762396m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-004: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 423292m && amount < 437882m && dailyTotal >= 64549m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-005: fee exception; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 27115m && amount < 518901m && dailyTotal >= 617405m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-006: reconciliation review; indicative fee 0.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 174950m && amount < 825632m && dailyTotal >= 3489517m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-007: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 361972m && amount < 1030741m && dailyTotal >= 6889907m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-008: settlement hold; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 888808m && amount < 983546m && dailyTotal >= 6826015m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-009: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 543251m && amount < 928604m && dailyTotal >= 6738410m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-010: settlement hold; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 285777m && amount < 1155458m && dailyTotal >= 4077920m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-011: reconciliation review; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 48870m && amount < 180762m && dailyTotal >= 3547069m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-012: fee exception; indicative fee 5.97 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 75956m && amount < 116208m && dailyTotal >= 6807458m && riskScore >= 55 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-013: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 585026m && amount < 685118m && dailyTotal >= 1370573m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-014: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 352157m && amount < 742203m && dailyTotal >= 562423m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-015: reconciliation review; indicative fee 7.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 52761m && amount < 431369m && dailyTotal >= 821555m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-016: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 899486m && amount < 1009834m && dailyTotal >= 6498427m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-017: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 152696m && amount < 1028715m && dailyTotal >= 7553805m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-018: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 792725m && amount < 1283433m && dailyTotal >= 567069m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-019: fee exception; indicative fee 1.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 845908m && amount < 991271m && dailyTotal >= 4732289m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-020: daily limit review; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 575818m && amount < 1229556m && dailyTotal >= 6419295m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-021: reconciliation review; indicative fee 7.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 455719m && amount < 665222m && dailyTotal >= 6119792m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-022: additional verification; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 688399m && amount < 993066m && dailyTotal >= 26133m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-023: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 721553m && amount < 1200626m && dailyTotal >= 4729133m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-024: daily limit review; indicative fee 0.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 576795m && amount < 845607m && dailyTotal >= 7400952m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-025: settlement hold; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 734581m && amount < 1095523m && dailyTotal >= 29664m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-026: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 281426m && amount < 866798m && dailyTotal >= 6645064m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-027: fee exception; indicative fee 8.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 83903m && amount < 349655m && dailyTotal >= 1663251m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-028: fee exception; indicative fee 8.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 852229m && amount < 1658383m && dailyTotal >= 4315954m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-029: additional verification; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 431061m && amount < 743559m && dailyTotal >= 6232792m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-030: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 745623m && amount < 1333835m && dailyTotal >= 5048889m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-031: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 624752m && amount < 998370m && dailyTotal >= 8025083m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-032: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 696294m && amount < 1375939m && dailyTotal >= 8017363m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-033: fee exception; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 878138m && amount < 1212274m && dailyTotal >= 7659795m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-034: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 591308m && amount < 1380970m && dailyTotal >= 5896999m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-035: fee exception; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 44550m && amount < 358203m && dailyTotal >= 6434894m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-036: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 431362m && amount < 1221046m && dailyTotal >= 3943427m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-037: settlement hold; indicative fee 5.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 301540m && amount < 467273m && dailyTotal >= 5651237m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-038: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 551812m && amount < 1147805m && dailyTotal >= 341900m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-039: settlement hold; indicative fee 9.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 897731m && amount < 1795901m && dailyTotal >= 3697355m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-040: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 405703m && amount < 705847m && dailyTotal >= 3949728m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-041: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 757548m && amount < 1208475m && dailyTotal >= 7111946m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-042: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 765208m && amount < 834511m && dailyTotal >= 1590701m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-043: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 805667m && amount < 1659093m && dailyTotal >= 2367055m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-044: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 94094m && amount < 102332m && dailyTotal >= 5531966m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-045: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 495656m && amount < 1240748m && dailyTotal >= 6403535m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-046: fee exception; indicative fee 7.08 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 557475m && amount < 729257m && dailyTotal >= 8022437m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-047: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 812612m && amount < 1133253m && dailyTotal >= 1801299m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-048: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 157655m && amount < 687136m && dailyTotal >= 8286727m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-049: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 493860m && amount < 541644m && dailyTotal >= 8581647m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-050: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 358123m && amount < 718500m && dailyTotal >= 4299286m && riskScore >= 21 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-051: fee exception; indicative fee 4.28 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 505434m && amount < 1244213m && dailyTotal >= 3785492m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-052: additional verification; indicative fee 3.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 106138m && amount < 562218m && dailyTotal >= 341844m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-053: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 659908m && amount < 1062547m && dailyTotal >= 1020033m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-054: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 8040m && amount < 20490m && dailyTotal >= 2306649m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-055: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 836208m && amount < 1660123m && dailyTotal >= 5112792m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-056: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 183383m && amount < 821224m && dailyTotal >= 130182m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-057: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 656791m && amount < 1433389m && dailyTotal >= 1966587m && riskScore >= 56 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-058: manual review; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 825375m && amount < 1137811m && dailyTotal >= 4197759m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-059: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 889922m && amount < 1283479m && dailyTotal >= 3578123m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-060: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 283487m && amount < 715933m && dailyTotal >= 5486166m && riskScore >= 67 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-061: fee exception; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 430203m && amount < 837470m && dailyTotal >= 5896662m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-062: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 475042m && amount < 1064683m && dailyTotal >= 8119560m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-063: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 379262m && amount < 707078m && dailyTotal >= 4666497m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-064: additional verification; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 869507m && amount < 1537364m && dailyTotal >= 7473264m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-065: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 328727m && amount < 669464m && dailyTotal >= 7885541m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-066: reconciliation review; indicative fee 5.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 189302m && amount < 683874m && dailyTotal >= 434691m && riskScore >= 88 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-067: reconciliation review; indicative fee 1.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 361599m && amount < 1071430m && dailyTotal >= 3399429m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-068: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 418095m && amount < 1043966m && dailyTotal >= 2626576m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-069: additional verification; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 700425m && amount < 1321245m && dailyTotal >= 8566944m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-070: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 326147m && amount < 891881m && dailyTotal >= 1765797m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-071: daily limit review; indicative fee 4.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 390401m && amount < 930911m && dailyTotal >= 8025491m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-072: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 7467m && amount < 430992m && dailyTotal >= 8313035m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-073: fee exception; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 521803m && amount < 1165332m && dailyTotal >= 71857m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-074: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 435194m && amount < 1020608m && dailyTotal >= 7965993m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-075: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 156478m && amount < 848347m && dailyTotal >= 4782259m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-076: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 812120m && amount < 1442243m && dailyTotal >= 5987346m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-077: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 700987m && amount < 1443352m && dailyTotal >= 4491600m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-078: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 334088m && amount < 496414m && dailyTotal >= 6320575m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-079: additional verification; indicative fee 2.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 11577m && amount < 27411m && dailyTotal >= 527963m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-080: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 78894m && amount < 630619m && dailyTotal >= 6482143m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-081: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 712118m && amount < 1341226m && dailyTotal >= 5463502m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-082: fee exception; indicative fee 1.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 213391m && amount < 368119m && dailyTotal >= 8513127m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-083: reconciliation review; indicative fee 8.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 372943m && amount < 682038m && dailyTotal >= 8304882m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-084: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 835706m && amount < 1482005m && dailyTotal >= 8018087m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-085: settlement hold; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 606412m && amount < 1480600m && dailyTotal >= 793819m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-086: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 73071m && amount < 155017m && dailyTotal >= 1822384m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-087: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 3578m && amount < 614344m && dailyTotal >= 6618340m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-088: additional verification; indicative fee 9.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 139974m && amount < 712857m && dailyTotal >= 516522m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-089: reconciliation review; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 362373m && amount < 1055735m && dailyTotal >= 4100165m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-090: manual review; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 899108m && amount < 1417291m && dailyTotal >= 6279623m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-091: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 41223m && amount < 582160m && dailyTotal >= 4138869m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00132-092: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 312246m && amount < 854273m && dailyTotal >= 518132m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-093: reconciliation review; indicative fee 9.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 122744m && amount < 488067m && dailyTotal >= 608780m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-094: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 506556m && amount < 1383016m && dailyTotal >= 4252114m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00132-095: fee exception; indicative fee 5.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 247350m && amount < 539461m && dailyTotal >= 1209976m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00132-096: reconciliation review; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 119239m && amount < 914072m && dailyTotal >= 3634892m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-097: reconciliation review; indicative fee 8.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 251942m && amount < 441767m && dailyTotal >= 6876652m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00132-098: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 65791m && amount < 740646m && dailyTotal >= 7454414m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00132-099: manual review; indicative fee 8.73 MYR");
            }
            return findings;
        }
    }
}
