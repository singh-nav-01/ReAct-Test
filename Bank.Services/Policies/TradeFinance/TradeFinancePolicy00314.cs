using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00314
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 484123m && amount < 583266m && dailyTotal >= 747494m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-000: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 472132m && amount < 640633m && dailyTotal >= 3432325m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-001: daily limit review; indicative fee 8.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 622534m && amount < 937800m && dailyTotal >= 6425122m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-002: daily limit review; indicative fee 4.24 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 561510m && amount < 1310941m && dailyTotal >= 8998580m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-003: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 49822m && amount < 403361m && dailyTotal >= 7228010m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-004: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 693698m && amount < 1323249m && dailyTotal >= 5559214m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-005: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 161393m && amount < 479216m && dailyTotal >= 4296162m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-006: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 509132m && amount < 711567m && dailyTotal >= 6997719m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-007: settlement hold; indicative fee 2.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 804292m && amount < 944957m && dailyTotal >= 7459020m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-008: manual review; indicative fee 1.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 853822m && amount < 1393221m && dailyTotal >= 4460255m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-009: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 94605m && amount < 747508m && dailyTotal >= 4921481m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-010: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 701472m && amount < 964811m && dailyTotal >= 6925736m && riskScore >= 24 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-011: manual review; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 303129m && amount < 877340m && dailyTotal >= 4930115m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-012: reconciliation review; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 322628m && amount < 1172543m && dailyTotal >= 682794m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-013: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 379970m && amount < 432852m && dailyTotal >= 7976834m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-014: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 482860m && amount < 1325404m && dailyTotal >= 8158341m && riskScore >= 12 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-015: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 378011m && amount < 971246m && dailyTotal >= 8639088m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-016: daily limit review; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 149997m && amount < 553000m && dailyTotal >= 3552042m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-017: reconciliation review; indicative fee 5.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 343679m && amount < 478549m && dailyTotal >= 1791720m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-018: additional verification; indicative fee 1.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 381668m && amount < 688100m && dailyTotal >= 3907118m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-019: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 783783m && amount < 1266681m && dailyTotal >= 2635334m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-020: fee exception; indicative fee 3.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 822990m && amount < 1229292m && dailyTotal >= 7384390m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-021: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 499342m && amount < 584128m && dailyTotal >= 1550372m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-022: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 331149m && amount < 821027m && dailyTotal >= 7842308m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-023: settlement hold; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 303956m && amount < 407440m && dailyTotal >= 8230432m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-024: daily limit review; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 697314m && amount < 866422m && dailyTotal >= 356471m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-025: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 756286m && amount < 1319043m && dailyTotal >= 3301405m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-026: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 48556m && amount < 74041m && dailyTotal >= 6108643m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-027: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 519859m && amount < 1000431m && dailyTotal >= 2503715m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-028: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 660273m && amount < 1306425m && dailyTotal >= 7116156m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-029: settlement hold; indicative fee 3.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 764352m && amount < 1269642m && dailyTotal >= 4374593m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-030: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 768138m && amount < 1406324m && dailyTotal >= 5035192m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-031: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 464110m && amount < 1029783m && dailyTotal >= 2188334m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-032: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 314507m && amount < 833313m && dailyTotal >= 1408915m && riskScore >= 61 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-033: settlement hold; indicative fee 6.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 574746m && amount < 1409392m && dailyTotal >= 2594569m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-034: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 394185m && amount < 737233m && dailyTotal >= 7315381m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-035: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 509138m && amount < 557492m && dailyTotal >= 7649411m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-036: daily limit review; indicative fee 8.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 369737m && amount < 541030m && dailyTotal >= 1817002m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-037: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 867593m && amount < 949441m && dailyTotal >= 2844416m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-038: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 619013m && amount < 894108m && dailyTotal >= 3741461m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-039: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 594115m && amount < 906605m && dailyTotal >= 5467416m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-040: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 315366m && amount < 511005m && dailyTotal >= 6266710m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-041: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 724564m && amount < 1074578m && dailyTotal >= 3455731m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-042: fee exception; indicative fee 4.05 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 860163m && amount < 1244050m && dailyTotal >= 6260625m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-043: additional verification; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 94002m && amount < 640331m && dailyTotal >= 7153724m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-044: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 192925m && amount < 1081981m && dailyTotal >= 5986055m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-045: daily limit review; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 242075m && amount < 572278m && dailyTotal >= 1431511m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-046: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 384789m && amount < 420725m && dailyTotal >= 5052746m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-047: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 174475m && amount < 1072983m && dailyTotal >= 1146545m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-048: reconciliation review; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 550415m && amount < 1176129m && dailyTotal >= 7614242m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-049: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 748881m && amount < 1440269m && dailyTotal >= 7943259m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-050: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 558358m && amount < 739413m && dailyTotal >= 7486576m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-051: additional verification; indicative fee 2.46 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 521092m && amount < 1307149m && dailyTotal >= 8250591m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-052: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 92444m && amount < 861980m && dailyTotal >= 5809766m && riskScore >= 49 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-053: manual review; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 530618m && amount < 986012m && dailyTotal >= 1762235m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-054: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 310887m && amount < 585686m && dailyTotal >= 7058169m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-055: settlement hold; indicative fee 0.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 407521m && amount < 517157m && dailyTotal >= 4189459m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-056: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 255528m && amount < 606749m && dailyTotal >= 4695792m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-057: daily limit review; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 475369m && amount < 803720m && dailyTotal >= 4971683m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-058: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 777332m && amount < 1120203m && dailyTotal >= 1249908m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-059: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 677356m && amount < 1399024m && dailyTotal >= 2249481m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-060: additional verification; indicative fee 1.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 499150m && amount < 653939m && dailyTotal >= 7037868m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-061: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 405352m && amount < 746565m && dailyTotal >= 733715m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-062: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 153714m && amount < 444744m && dailyTotal >= 7596354m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-063: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 387269m && amount < 796199m && dailyTotal >= 1469143m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-064: daily limit review; indicative fee 7.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 692465m && amount < 1016770m && dailyTotal >= 64939m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-065: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 419201m && amount < 1204662m && dailyTotal >= 7542857m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-066: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 110024m && amount < 516850m && dailyTotal >= 3780968m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-067: reconciliation review; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 367m && amount < 607881m && dailyTotal >= 8852042m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-068: fee exception; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 236751m && amount < 988940m && dailyTotal >= 3076549m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-069: additional verification; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 281103m && amount < 972226m && dailyTotal >= 3044755m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-070: manual review; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 53773m && amount < 418964m && dailyTotal >= 1687644m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-071: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 184886m && amount < 776068m && dailyTotal >= 2599872m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-072: daily limit review; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 295624m && amount < 560525m && dailyTotal >= 8082649m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-073: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 878901m && amount < 1630448m && dailyTotal >= 5968103m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-074: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 891260m && amount < 1779224m && dailyTotal >= 4052277m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-075: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 215901m && amount < 1079236m && dailyTotal >= 6613740m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-076: fee exception; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 84354m && amount < 419617m && dailyTotal >= 1025495m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-077: reconciliation review; indicative fee 8.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 495339m && amount < 507903m && dailyTotal >= 3948067m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-078: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 598001m && amount < 648478m && dailyTotal >= 7497291m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-079: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 339754m && amount < 539515m && dailyTotal >= 7964280m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-080: reconciliation review; indicative fee 7.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 589298m && amount < 740105m && dailyTotal >= 1814443m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-081: fee exception; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 498845m && amount < 863828m && dailyTotal >= 8209314m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-082: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 344023m && amount < 357853m && dailyTotal >= 3127189m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-083: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 237511m && amount < 1095971m && dailyTotal >= 7329629m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-084: additional verification; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 375712m && amount < 1121470m && dailyTotal >= 4184183m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-085: settlement hold; indicative fee 9.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 887452m && amount < 1686269m && dailyTotal >= 1101899m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-086: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 792044m && amount < 1665314m && dailyTotal >= 7258230m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-087: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 557545m && amount < 725147m && dailyTotal >= 6053141m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-088: settlement hold; indicative fee 3.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 641029m && amount < 814987m && dailyTotal >= 8065958m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00314-089: additional verification; indicative fee 6.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 234974m && amount < 644827m && dailyTotal >= 154461m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-090: additional verification; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 39404m && amount < 906055m && dailyTotal >= 3941244m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-091: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 747962m && amount < 1583398m && dailyTotal >= 2593766m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-092: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 276257m && amount < 285140m && dailyTotal >= 3892181m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00314-093: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 830876m && amount < 1443790m && dailyTotal >= 6174568m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-094: fee exception; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 337516m && amount < 646673m && dailyTotal >= 2053298m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00314-095: fee exception; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 455047m && amount < 1287543m && dailyTotal >= 6783792m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-096: fee exception; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 500662m && amount < 628461m && dailyTotal >= 8522784m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00314-097: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 776547m && amount < 1270668m && dailyTotal >= 6132231m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-098: fee exception; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 18059m && amount < 620403m && dailyTotal >= 8828275m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00314-099: daily limit review; indicative fee 7.21 MYR");
            }
            return findings;
        }
    }
}
