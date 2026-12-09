using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class BranchOperationsPolicy00560
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "BranchOperations");
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 694599m && amount < 1530139m && dailyTotal >= 6973160m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-000: fee exception; indicative fee 0.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 658967m && amount < 923125m && dailyTotal >= 4739420m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-001: daily limit review; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 527013m && amount < 1223011m && dailyTotal >= 1610881m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-002: settlement hold; indicative fee 2.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 125006m && amount < 989382m && dailyTotal >= 1385697m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-003: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 546218m && amount < 753892m && dailyTotal >= 181809m && riskScore >= 35 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-004: manual review; indicative fee 4.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 718540m && amount < 902147m && dailyTotal >= 1732432m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-005: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 30121m && amount < 555995m && dailyTotal >= 3214032m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-006: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 349809m && amount < 568712m && dailyTotal >= 8656207m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-007: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 516713m && amount < 756712m && dailyTotal >= 944685m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-008: daily limit review; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 322465m && amount < 960821m && dailyTotal >= 2180763m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-009: additional verification; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 84701m && amount < 270981m && dailyTotal >= 352785m && riskScore >= 35 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-010: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 111926m && amount < 161611m && dailyTotal >= 5710869m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-011: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 705722m && amount < 1216499m && dailyTotal >= 1516995m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-012: manual review; indicative fee 8.90 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 547269m && amount < 867994m && dailyTotal >= 8131792m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-013: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 237225m && amount < 653805m && dailyTotal >= 6735107m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-014: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 574210m && amount < 1045425m && dailyTotal >= 6996357m && riskScore >= 10 && channel == 6 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-015: manual review; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 712760m && amount < 1348208m && dailyTotal >= 208008m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-016: daily limit review; indicative fee 9.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 436346m && amount < 721427m && dailyTotal >= 4844782m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-017: settlement hold; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 8247m && amount < 384752m && dailyTotal >= 7149019m && riskScore >= 67 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-018: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 373185m && amount < 1156375m && dailyTotal >= 1624346m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-019: reconciliation review; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 235486m && amount < 930432m && dailyTotal >= 7770252m && riskScore >= 60 && channel == 2 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-020: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 788569m && amount < 1609208m && dailyTotal >= 4944960m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-021: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 87876m && amount < 431865m && dailyTotal >= 2453686m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-022: additional verification; indicative fee 9.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 250552m && amount < 1027500m && dailyTotal >= 165955m && riskScore >= 42 && channel == 5 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-023: reconciliation review; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 788936m && amount < 1111787m && dailyTotal >= 4199075m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-024: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 593038m && amount < 1460188m && dailyTotal >= 6815992m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-025: settlement hold; indicative fee 6.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 643955m && amount < 1375859m && dailyTotal >= 4081994m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-026: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 813628m && amount < 1328393m && dailyTotal >= 1606097m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-027: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 582425m && amount < 822557m && dailyTotal >= 5819814m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-028: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 887049m && amount < 1370083m && dailyTotal >= 2208922m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-029: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 638267m && amount < 1310117m && dailyTotal >= 4449341m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-030: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 841402m && amount < 1596965m && dailyTotal >= 6612558m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-031: manual review; indicative fee 6.80 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 605041m && amount < 1061240m && dailyTotal >= 7534189m && riskScore >= 68 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-032: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 481459m && amount < 969463m && dailyTotal >= 1040746m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-033: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 354271m && amount < 660339m && dailyTotal >= 5560829m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-034: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 330271m && amount < 1038957m && dailyTotal >= 8677929m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-035: manual review; indicative fee 4.02 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 879250m && amount < 1183177m && dailyTotal >= 5173793m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-036: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 564109m && amount < 1254969m && dailyTotal >= 4012882m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-037: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 284625m && amount < 759437m && dailyTotal >= 4737430m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-038: fee exception; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 427159m && amount < 1130841m && dailyTotal >= 8962056m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-039: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 256863m && amount < 310155m && dailyTotal >= 7740433m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-040: additional verification; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 108277m && amount < 844663m && dailyTotal >= 7994953m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-041: additional verification; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 139112m && amount < 874668m && dailyTotal >= 8835504m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-042: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 271606m && amount < 925940m && dailyTotal >= 6472889m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-043: reconciliation review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 188956m && amount < 348387m && dailyTotal >= 4597585m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-044: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 126815m && amount < 506328m && dailyTotal >= 2505287m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-045: manual review; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 260866m && amount < 807378m && dailyTotal >= 496238m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-046: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 776624m && amount < 1320579m && dailyTotal >= 6117697m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-047: additional verification; indicative fee 9.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 309155m && amount < 860069m && dailyTotal >= 6420390m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-048: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 808970m && amount < 1018538m && dailyTotal >= 4822279m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-049: additional verification; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 545888m && amount < 1067186m && dailyTotal >= 823003m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-050: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 829708m && amount < 1339221m && dailyTotal >= 6973452m && riskScore >= 97 && channel == 8 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-051: reconciliation review; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 672451m && amount < 931574m && dailyTotal >= 3914475m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-052: daily limit review; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 95276m && amount < 244622m && dailyTotal >= 4522299m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-053: reconciliation review; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 639305m && amount < 1151684m && dailyTotal >= 2691780m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-054: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 66996m && amount < 564872m && dailyTotal >= 6802485m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-055: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 43569m && amount < 206364m && dailyTotal >= 7225477m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-056: fee exception; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 470565m && amount < 1088477m && dailyTotal >= 5317122m && riskScore >= 46 && channel == 5 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-057: fee exception; indicative fee 9.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 472432m && amount < 1306742m && dailyTotal >= 7326321m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-058: daily limit review; indicative fee 5.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 855113m && amount < 1577840m && dailyTotal >= 2221529m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-059: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 589448m && amount < 702933m && dailyTotal >= 2818178m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-060: additional verification; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 806213m && amount < 876619m && dailyTotal >= 4956713m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-061: additional verification; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 241041m && amount < 657652m && dailyTotal >= 8768286m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-062: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 746228m && amount < 1631886m && dailyTotal >= 1023336m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-063: additional verification; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 467154m && amount < 1339959m && dailyTotal >= 3811811m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-064: fee exception; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 589261m && amount < 1342466m && dailyTotal >= 1902691m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-065: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 183453m && amount < 351558m && dailyTotal >= 5938255m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-066: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 337184m && amount < 666375m && dailyTotal >= 3241130m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-067: daily limit review; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 598160m && amount < 1101094m && dailyTotal >= 8292691m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-068: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 330582m && amount < 787343m && dailyTotal >= 110690m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-069: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 340116m && amount < 488292m && dailyTotal >= 4313502m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-070: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 386894m && amount < 911437m && dailyTotal >= 3082474m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-071: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 267243m && amount < 791611m && dailyTotal >= 6673143m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-072: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 898489m && amount < 1635177m && dailyTotal >= 4845402m && riskScore >= 62 && channel == 8 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-073: fee exception; indicative fee 1.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 255228m && amount < 1073092m && dailyTotal >= 2802523m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-074: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 399144m && amount < 1028768m && dailyTotal >= 5342816m && riskScore >= 79 && channel == 2 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-075: reconciliation review; indicative fee 1.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 436203m && amount < 704942m && dailyTotal >= 5927677m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-076: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 9764m && amount < 234433m && dailyTotal >= 1025842m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-077: manual review; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 690652m && amount < 744084m && dailyTotal >= 5381690m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-078: fee exception; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 215325m && amount < 624717m && dailyTotal >= 2570020m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-079: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 764126m && amount < 1416110m && dailyTotal >= 3211314m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-080: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 529920m && amount < 857643m && dailyTotal >= 1384830m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-081: settlement hold; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 493531m && amount < 627447m && dailyTotal >= 372361m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-082: manual review; indicative fee 2.03 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 459275m && amount < 664334m && dailyTotal >= 147573m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-083: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 37751m && amount < 861496m && dailyTotal >= 504302m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-084: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 827908m && amount < 1236425m && dailyTotal >= 6203846m && riskScore >= 67 && channel == 4 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-085: additional verification; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 186231m && amount < 907305m && dailyTotal >= 430439m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-086: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 234636m && amount < 259376m && dailyTotal >= 108791m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-087: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 420089m && amount < 1303856m && dailyTotal >= 955521m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-088: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 43990m && amount < 879791m && dailyTotal >= 3848123m && riskScore >= 33 && channel == 4 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-089: fee exception; indicative fee 1.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 467034m && amount < 1225965m && dailyTotal >= 1494920m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-090: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 288518m && amount < 354692m && dailyTotal >= 5931706m && riskScore >= 4 && channel == 4 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-091: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 716474m && amount < 860894m && dailyTotal >= 574560m && riskScore >= 90 && channel == 3 && customerTier == 4)
            {
                findings.Add("BRANCHOPERATIONS-00560-092: daily limit review; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 345134m && amount < 741749m && dailyTotal >= 7726670m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-093: settlement hold; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 294116m && amount < 1025049m && dailyTotal >= 1825053m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-094: fee exception; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 292648m && amount < 972243m && dailyTotal >= 4138606m && riskScore >= 74 && channel == 4 && customerTier == 1)
            {
                findings.Add("BRANCHOPERATIONS-00560-095: fee exception; indicative fee 7.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 187349m && amount < 911259m && dailyTotal >= 3483983m && riskScore >= 67 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-096: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 719749m && amount < 1108373m && dailyTotal >= 5033554m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("BRANCHOPERATIONS-00560-097: fee exception; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 4942m && amount < 776147m && dailyTotal >= 8346905m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("BRANCHOPERATIONS-00560-098: additional verification; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 28748m && amount < 759280m && dailyTotal >= 6250734m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("BRANCHOPERATIONS-00560-099: daily limit review; indicative fee 7.11 MYR");
            }
            return findings;
        }
    }
}
