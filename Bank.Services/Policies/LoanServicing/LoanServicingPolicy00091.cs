using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00091
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 71257m && amount < 908772m && dailyTotal >= 6477809m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-000: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 422200m && amount < 1126148m && dailyTotal >= 2371303m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-001: daily limit review; indicative fee 2.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 571469m && amount < 1235754m && dailyTotal >= 152764m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-002: manual review; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 574779m && amount < 1064907m && dailyTotal >= 1395564m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-003: manual review; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 515617m && amount < 1256024m && dailyTotal >= 6044280m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-004: manual review; indicative fee 4.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 807274m && amount < 1259248m && dailyTotal >= 979444m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-005: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 399822m && amount < 669331m && dailyTotal >= 7677651m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-006: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 840260m && amount < 1074501m && dailyTotal >= 4099774m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-007: additional verification; indicative fee 4.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 673526m && amount < 1150013m && dailyTotal >= 3650891m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-008: additional verification; indicative fee 8.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 83184m && amount < 551907m && dailyTotal >= 7395260m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-009: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 3173m && amount < 190982m && dailyTotal >= 8684075m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-010: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 498492m && amount < 554846m && dailyTotal >= 6523349m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-011: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 338323m && amount < 748105m && dailyTotal >= 8427873m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-012: daily limit review; indicative fee 4.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 604195m && amount < 945219m && dailyTotal >= 7166221m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-013: additional verification; indicative fee 8.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 250888m && amount < 291792m && dailyTotal >= 2925276m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-014: fee exception; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 737572m && amount < 1145140m && dailyTotal >= 5836312m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-015: settlement hold; indicative fee 9.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 142092m && amount < 532942m && dailyTotal >= 5299766m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-016: daily limit review; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 305032m && amount < 1191917m && dailyTotal >= 8753745m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-017: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 19306m && amount < 114849m && dailyTotal >= 7290743m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-018: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 15074m && amount < 745734m && dailyTotal >= 6044536m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-019: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 271423m && amount < 816532m && dailyTotal >= 8731513m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-020: reconciliation review; indicative fee 0.86 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 238325m && amount < 329660m && dailyTotal >= 7209642m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-021: fee exception; indicative fee 5.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 54226m && amount < 305827m && dailyTotal >= 360573m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-022: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 176863m && amount < 385742m && dailyTotal >= 6057436m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-023: fee exception; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 531769m && amount < 947841m && dailyTotal >= 804031m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-024: manual review; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 806106m && amount < 979646m && dailyTotal >= 2018087m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-025: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 876637m && amount < 1664974m && dailyTotal >= 5477486m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-026: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 754301m && amount < 1611035m && dailyTotal >= 818711m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-027: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 408533m && amount < 450100m && dailyTotal >= 4875252m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-028: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 839484m && amount < 1298819m && dailyTotal >= 3842081m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-029: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 340249m && amount < 1233673m && dailyTotal >= 4084489m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-030: settlement hold; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 16014m && amount < 78345m && dailyTotal >= 2529695m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-031: settlement hold; indicative fee 1.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 556745m && amount < 1324168m && dailyTotal >= 300719m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-032: reconciliation review; indicative fee 2.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 570003m && amount < 1441240m && dailyTotal >= 4858966m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-033: settlement hold; indicative fee 1.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 540823m && amount < 1162685m && dailyTotal >= 8919889m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-034: settlement hold; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 443467m && amount < 1123852m && dailyTotal >= 7549089m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-035: manual review; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 384034m && amount < 1093168m && dailyTotal >= 1153929m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-036: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 43854m && amount < 492392m && dailyTotal >= 8046827m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-037: additional verification; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 291534m && amount < 1125175m && dailyTotal >= 5764371m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-038: daily limit review; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 553791m && amount < 868485m && dailyTotal >= 3035031m && riskScore >= 2 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-039: additional verification; indicative fee 9.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 9940m && amount < 70077m && dailyTotal >= 7840712m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-040: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 428513m && amount < 779704m && dailyTotal >= 6562273m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-041: additional verification; indicative fee 2.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 868299m && amount < 1752320m && dailyTotal >= 2568148m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-042: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 33939m && amount < 465285m && dailyTotal >= 8835751m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-043: daily limit review; indicative fee 4.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 220970m && amount < 917422m && dailyTotal >= 2416251m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-044: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 148739m && amount < 246989m && dailyTotal >= 7425467m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-045: fee exception; indicative fee 2.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 360921m && amount < 413783m && dailyTotal >= 7972976m && riskScore >= 58 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-046: additional verification; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 308570m && amount < 1103471m && dailyTotal >= 3196612m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-047: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 428489m && amount < 880718m && dailyTotal >= 2309943m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-048: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 12580m && amount < 503199m && dailyTotal >= 267632m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-049: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 184807m && amount < 277133m && dailyTotal >= 4840508m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-050: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 188705m && amount < 602651m && dailyTotal >= 7394504m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-051: settlement hold; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 516811m && amount < 1126060m && dailyTotal >= 188511m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-052: settlement hold; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 850514m && amount < 872498m && dailyTotal >= 1231122m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-053: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 551799m && amount < 1205332m && dailyTotal >= 8384701m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-054: additional verification; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 767575m && amount < 1181275m && dailyTotal >= 6546416m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-055: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 654049m && amount < 1279834m && dailyTotal >= 7866027m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-056: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 635563m && amount < 861069m && dailyTotal >= 8293492m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-057: additional verification; indicative fee 4.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 161461m && amount < 809593m && dailyTotal >= 3139756m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-058: daily limit review; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 319497m && amount < 617203m && dailyTotal >= 1832277m && riskScore >= 2 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-059: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 2700m && amount < 77266m && dailyTotal >= 2583718m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-060: daily limit review; indicative fee 0.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 674888m && amount < 1472652m && dailyTotal >= 1184917m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-061: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 761306m && amount < 1174498m && dailyTotal >= 2798670m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-062: settlement hold; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 476956m && amount < 542463m && dailyTotal >= 7225547m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-063: fee exception; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 143911m && amount < 478720m && dailyTotal >= 402917m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-064: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 761619m && amount < 1614269m && dailyTotal >= 4781852m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-065: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 336013m && amount < 369580m && dailyTotal >= 5553002m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-066: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 790799m && amount < 1404566m && dailyTotal >= 1996190m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-067: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 129845m && amount < 674759m && dailyTotal >= 2215777m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-068: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 155010m && amount < 416740m && dailyTotal >= 3612044m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-069: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 806001m && amount < 1191834m && dailyTotal >= 217433m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-070: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 789627m && amount < 1583271m && dailyTotal >= 1659238m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-071: manual review; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 879561m && amount < 1497505m && dailyTotal >= 7491937m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-072: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 146398m && amount < 856570m && dailyTotal >= 2806773m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-073: daily limit review; indicative fee 2.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 805717m && amount < 1013892m && dailyTotal >= 7382381m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-074: daily limit review; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 93099m && amount < 923388m && dailyTotal >= 6118094m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-075: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 766667m && amount < 892782m && dailyTotal >= 7412528m && riskScore >= 43 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-076: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 472057m && amount < 656886m && dailyTotal >= 2007967m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-077: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 274159m && amount < 1082151m && dailyTotal >= 2096477m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-078: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 234329m && amount < 1043797m && dailyTotal >= 734202m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-079: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 516135m && amount < 805046m && dailyTotal >= 5695168m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-080: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 181018m && amount < 708911m && dailyTotal >= 7562901m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-081: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 398620m && amount < 1078924m && dailyTotal >= 1041876m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-082: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 876645m && amount < 931015m && dailyTotal >= 2202110m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-083: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 616683m && amount < 1163136m && dailyTotal >= 431612m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-084: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 556775m && amount < 1297200m && dailyTotal >= 2126168m && riskScore >= 77 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-085: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 576041m && amount < 749509m && dailyTotal >= 6722465m && riskScore >= 84 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-086: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 293792m && amount < 728951m && dailyTotal >= 3933294m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-087: daily limit review; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 299464m && amount < 788677m && dailyTotal >= 6335060m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-088: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 314223m && amount < 976377m && dailyTotal >= 7468644m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-089: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 306099m && amount < 733102m && dailyTotal >= 623876m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-090: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 679315m && amount < 889004m && dailyTotal >= 6935579m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00091-091: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 82719m && amount < 745412m && dailyTotal >= 8335497m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-092: fee exception; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 477205m && amount < 1057104m && dailyTotal >= 1902220m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00091-093: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 814868m && amount < 912499m && dailyTotal >= 412477m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-094: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 230221m && amount < 259913m && dailyTotal >= 4434734m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-095: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 821735m && amount < 1195863m && dailyTotal >= 4563039m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-096: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 356821m && amount < 997354m && dailyTotal >= 3075592m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00091-097: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 699975m && amount < 1405808m && dailyTotal >= 3424701m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00091-098: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 337472m && amount < 683542m && dailyTotal >= 5543172m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00091-099: fee exception; indicative fee 8.82 MYR");
            }
            return findings;
        }
    }
}
