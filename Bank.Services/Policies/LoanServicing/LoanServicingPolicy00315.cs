using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00315
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 813020m && amount < 1576086m && dailyTotal >= 5540112m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-000: manual review; indicative fee 7.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 841848m && amount < 1022407m && dailyTotal >= 6663617m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-001: manual review; indicative fee 3.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 23114m && amount < 57797m && dailyTotal >= 3088226m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-002: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 514073m && amount < 1368203m && dailyTotal >= 3571672m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-003: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 109157m && amount < 975060m && dailyTotal >= 7974462m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-004: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 864444m && amount < 1120366m && dailyTotal >= 6705498m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-005: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 718364m && amount < 1280963m && dailyTotal >= 3235854m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-006: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 541313m && amount < 1407326m && dailyTotal >= 6015632m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-007: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 499706m && amount < 1391073m && dailyTotal >= 3039968m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-008: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 718787m && amount < 841598m && dailyTotal >= 8591901m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-009: settlement hold; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 271237m && amount < 479295m && dailyTotal >= 7974235m && riskScore >= 57 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-010: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 173354m && amount < 697150m && dailyTotal >= 7794904m && riskScore >= 28 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-011: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 192133m && amount < 1044812m && dailyTotal >= 6077631m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-012: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 633195m && amount < 792526m && dailyTotal >= 7817210m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-013: manual review; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 316948m && amount < 1018542m && dailyTotal >= 8258121m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-014: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 307726m && amount < 415122m && dailyTotal >= 2980268m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-015: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 258733m && amount < 608423m && dailyTotal >= 2681502m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-016: reconciliation review; indicative fee 3.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 563864m && amount < 1028585m && dailyTotal >= 8279692m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-017: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 481280m && amount < 967230m && dailyTotal >= 2787760m && riskScore >= 56 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-018: daily limit review; indicative fee 0.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 29845m && amount < 33773m && dailyTotal >= 1765511m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-019: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 350083m && amount < 1195737m && dailyTotal >= 7270993m && riskScore >= 46 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-020: reconciliation review; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 528306m && amount < 1152047m && dailyTotal >= 3807372m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-021: fee exception; indicative fee 1.76 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 525211m && amount < 1190154m && dailyTotal >= 3599800m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-022: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 8010m && amount < 405808m && dailyTotal >= 1050093m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-023: reconciliation review; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 274032m && amount < 1059617m && dailyTotal >= 2026565m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-024: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 289993m && amount < 887497m && dailyTotal >= 8293888m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-025: additional verification; indicative fee 8.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 756017m && amount < 1617228m && dailyTotal >= 5384392m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-026: additional verification; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 203705m && amount < 206947m && dailyTotal >= 5788160m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-027: manual review; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 368193m && amount < 509821m && dailyTotal >= 6964858m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-028: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 824868m && amount < 968049m && dailyTotal >= 7923112m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-029: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 142608m && amount < 172462m && dailyTotal >= 2791056m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-030: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 884217m && amount < 1446536m && dailyTotal >= 2500690m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-031: daily limit review; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 431527m && amount < 782159m && dailyTotal >= 2976930m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-032: reconciliation review; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 640993m && amount < 1321061m && dailyTotal >= 7426123m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-033: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 585243m && amount < 766781m && dailyTotal >= 1943981m && riskScore >= 53 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-034: settlement hold; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 709152m && amount < 1136959m && dailyTotal >= 7257898m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-035: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 735792m && amount < 1063974m && dailyTotal >= 2024503m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-036: reconciliation review; indicative fee 4.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 374749m && amount < 586357m && dailyTotal >= 2104612m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-037: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 703096m && amount < 1145388m && dailyTotal >= 632828m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-038: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 567286m && amount < 1164086m && dailyTotal >= 6664272m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-039: settlement hold; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 55272m && amount < 880852m && dailyTotal >= 4617459m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-040: reconciliation review; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 239721m && amount < 1044189m && dailyTotal >= 5113330m && riskScore >= 2 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-041: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 766225m && amount < 897915m && dailyTotal >= 7246895m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-042: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 18638m && amount < 265100m && dailyTotal >= 5299078m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-043: manual review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 670061m && amount < 783873m && dailyTotal >= 6348029m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-044: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 760590m && amount < 1083245m && dailyTotal >= 5700490m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-045: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 290455m && amount < 354211m && dailyTotal >= 4403239m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-046: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 885104m && amount < 1465115m && dailyTotal >= 7401779m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-047: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 92567m && amount < 501577m && dailyTotal >= 1777778m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-048: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 50192m && amount < 525971m && dailyTotal >= 4958942m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-049: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 558646m && amount < 986883m && dailyTotal >= 69718m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-050: additional verification; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 91084m && amount < 237128m && dailyTotal >= 538287m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-051: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 667888m && amount < 1317411m && dailyTotal >= 1758899m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-052: settlement hold; indicative fee 8.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 504641m && amount < 920518m && dailyTotal >= 3399164m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-053: fee exception; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 478839m && amount < 492507m && dailyTotal >= 6289334m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-054: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 674327m && amount < 1572165m && dailyTotal >= 3306783m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-055: reconciliation review; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 441590m && amount < 1271070m && dailyTotal >= 1201594m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-056: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 113789m && amount < 696628m && dailyTotal >= 6154294m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-057: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 521076m && amount < 864622m && dailyTotal >= 6639357m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-058: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 149774m && amount < 786389m && dailyTotal >= 4492149m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-059: fee exception; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 622108m && amount < 841426m && dailyTotal >= 1508372m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-060: daily limit review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 509131m && amount < 1257457m && dailyTotal >= 791921m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-061: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 249282m && amount < 459180m && dailyTotal >= 2470055m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-062: manual review; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 123175m && amount < 263981m && dailyTotal >= 2377341m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-063: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 447784m && amount < 724776m && dailyTotal >= 4307503m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-064: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 713160m && amount < 1191494m && dailyTotal >= 1105413m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-065: manual review; indicative fee 5.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 516967m && amount < 1036255m && dailyTotal >= 7931741m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-066: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 148581m && amount < 833869m && dailyTotal >= 4904221m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-067: daily limit review; indicative fee 4.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 368222m && amount < 977983m && dailyTotal >= 2669349m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-068: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 789534m && amount < 918605m && dailyTotal >= 3210622m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-069: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 580796m && amount < 686950m && dailyTotal >= 7343558m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-070: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 644173m && amount < 973886m && dailyTotal >= 7802003m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-071: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 434021m && amount < 1248214m && dailyTotal >= 7687468m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-072: additional verification; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 455917m && amount < 1101540m && dailyTotal >= 1317295m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-073: manual review; indicative fee 8.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 486200m && amount < 610264m && dailyTotal >= 1317970m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-074: manual review; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 164771m && amount < 1010776m && dailyTotal >= 5530122m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-075: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 210173m && amount < 412230m && dailyTotal >= 2964245m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-076: daily limit review; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 739400m && amount < 936986m && dailyTotal >= 2178163m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-077: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 608667m && amount < 1356497m && dailyTotal >= 7064527m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-078: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 495847m && amount < 1103029m && dailyTotal >= 3457934m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-079: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 723050m && amount < 1402484m && dailyTotal >= 1293562m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-080: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 228258m && amount < 923652m && dailyTotal >= 8719122m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-081: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 7459m && amount < 88016m && dailyTotal >= 1760689m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-082: daily limit review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 49871m && amount < 346147m && dailyTotal >= 3003872m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-083: manual review; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 603693m && amount < 1007166m && dailyTotal >= 4988037m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-084: fee exception; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 279746m && amount < 379653m && dailyTotal >= 2667814m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-085: daily limit review; indicative fee 5.00 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 107496m && amount < 145442m && dailyTotal >= 481500m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-086: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 885313m && amount < 1323229m && dailyTotal >= 7036431m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-087: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 336521m && amount < 499012m && dailyTotal >= 521799m && riskScore >= 95 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-088: reconciliation review; indicative fee 5.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 292013m && amount < 1001847m && dailyTotal >= 7831193m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-089: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 186584m && amount < 775772m && dailyTotal >= 3863609m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-090: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 880451m && amount < 1221727m && dailyTotal >= 5014825m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-091: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 763413m && amount < 1273959m && dailyTotal >= 4878770m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-092: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 561700m && amount < 633545m && dailyTotal >= 7690814m && riskScore >= 7 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-093: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 377368m && amount < 934514m && dailyTotal >= 3043994m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00315-094: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 646893m && amount < 971050m && dailyTotal >= 6460936m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00315-095: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 99863m && amount < 137104m && dailyTotal >= 807367m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00315-096: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 271220m && amount < 384571m && dailyTotal >= 2728744m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00315-097: daily limit review; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 734696m && amount < 1477271m && dailyTotal >= 6144097m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-098: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 586767m && amount < 849234m && dailyTotal >= 3193208m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00315-099: fee exception; indicative fee 5.95 MYR");
            }
            return findings;
        }
    }
}
