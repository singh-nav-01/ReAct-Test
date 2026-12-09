using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00139
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 567264m && amount < 799364m && dailyTotal >= 6982487m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-000: additional verification; indicative fee 2.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 324581m && amount < 795233m && dailyTotal >= 615982m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-001: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 573746m && amount < 650170m && dailyTotal >= 538851m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-002: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 54811m && amount < 224829m && dailyTotal >= 8364186m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-003: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 322390m && amount < 387464m && dailyTotal >= 2448041m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-004: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 143467m && amount < 895930m && dailyTotal >= 6509629m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-005: additional verification; indicative fee 8.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 18530m && amount < 296679m && dailyTotal >= 1459629m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-006: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 170480m && amount < 968445m && dailyTotal >= 6272280m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-007: settlement hold; indicative fee 1.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 152793m && amount < 860063m && dailyTotal >= 4022597m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-008: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 457370m && amount < 781041m && dailyTotal >= 5871783m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-009: reconciliation review; indicative fee 0.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 391844m && amount < 953331m && dailyTotal >= 6713812m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-010: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 278417m && amount < 651078m && dailyTotal >= 6468198m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-011: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 802343m && amount < 1041704m && dailyTotal >= 4041268m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-012: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 558060m && amount < 1106664m && dailyTotal >= 7424825m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-013: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 260706m && amount < 273722m && dailyTotal >= 1640012m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-014: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 841253m && amount < 1487837m && dailyTotal >= 1737934m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-015: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 379967m && amount < 1218948m && dailyTotal >= 1984362m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-016: fee exception; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 147717m && amount < 605515m && dailyTotal >= 8362473m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-017: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 559740m && amount < 1010264m && dailyTotal >= 8715310m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-018: fee exception; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 179868m && amount < 221420m && dailyTotal >= 1019604m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-019: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 473846m && amount < 787065m && dailyTotal >= 5047795m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-020: manual review; indicative fee 4.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 75462m && amount < 129487m && dailyTotal >= 1406853m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-021: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 295808m && amount < 716634m && dailyTotal >= 5754562m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-022: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 59656m && amount < 731421m && dailyTotal >= 3951729m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-023: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 70324m && amount < 616396m && dailyTotal >= 3902521m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-024: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 229540m && amount < 588004m && dailyTotal >= 5249229m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-025: fee exception; indicative fee 5.28 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 790802m && amount < 1238559m && dailyTotal >= 3180155m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-026: manual review; indicative fee 6.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 723177m && amount < 837240m && dailyTotal >= 5140853m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-027: reconciliation review; indicative fee 5.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 19114m && amount < 803921m && dailyTotal >= 3842573m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-028: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 424704m && amount < 710154m && dailyTotal >= 4169627m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-029: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 365978m && amount < 931434m && dailyTotal >= 4139239m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-030: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 459455m && amount < 563357m && dailyTotal >= 4017578m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-031: settlement hold; indicative fee 9.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 606147m && amount < 1346233m && dailyTotal >= 7656106m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-032: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 123582m && amount < 1010049m && dailyTotal >= 6542093m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-033: reconciliation review; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 274666m && amount < 1048475m && dailyTotal >= 8285196m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-034: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 731784m && amount < 1604542m && dailyTotal >= 5002906m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-035: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 649676m && amount < 1379191m && dailyTotal >= 427912m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-036: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 61913m && amount < 519764m && dailyTotal >= 2731632m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-037: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 356244m && amount < 923013m && dailyTotal >= 7810092m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-038: fee exception; indicative fee 4.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 81927m && amount < 914710m && dailyTotal >= 916856m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-039: settlement hold; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 20904m && amount < 224502m && dailyTotal >= 253122m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-040: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 821900m && amount < 1163147m && dailyTotal >= 2288995m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-041: reconciliation review; indicative fee 7.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 729698m && amount < 1341762m && dailyTotal >= 1884264m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-042: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 483128m && amount < 885725m && dailyTotal >= 7635481m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-043: manual review; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 688315m && amount < 798719m && dailyTotal >= 5329038m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-044: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 35485m && amount < 325806m && dailyTotal >= 2477418m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-045: reconciliation review; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 528728m && amount < 714525m && dailyTotal >= 6961078m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-046: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 496468m && amount < 929352m && dailyTotal >= 2773818m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-047: reconciliation review; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 698593m && amount < 1034856m && dailyTotal >= 6692010m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-048: reconciliation review; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 38102m && amount < 174645m && dailyTotal >= 2661766m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-049: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 14387m && amount < 384786m && dailyTotal >= 4914127m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-050: additional verification; indicative fee 0.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 714874m && amount < 1131257m && dailyTotal >= 2344971m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-051: manual review; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 560994m && amount < 1220264m && dailyTotal >= 1910373m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-052: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 652687m && amount < 1273782m && dailyTotal >= 391794m && riskScore >= 22 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-053: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 404143m && amount < 788945m && dailyTotal >= 7157328m && riskScore >= 90 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-054: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 476922m && amount < 658276m && dailyTotal >= 3227963m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-055: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 55757m && amount < 919819m && dailyTotal >= 8497577m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-056: reconciliation review; indicative fee 0.93 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 592967m && amount < 846316m && dailyTotal >= 2750619m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-057: manual review; indicative fee 2.48 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 763773m && amount < 1418172m && dailyTotal >= 6786373m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-058: settlement hold; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 893274m && amount < 1656138m && dailyTotal >= 2334402m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-059: manual review; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 818595m && amount < 1547677m && dailyTotal >= 1256385m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-060: daily limit review; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 880337m && amount < 911178m && dailyTotal >= 7357594m && riskScore >= 28 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-061: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 236643m && amount < 576102m && dailyTotal >= 3334316m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-062: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 292765m && amount < 893303m && dailyTotal >= 6219927m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-063: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 635740m && amount < 1033934m && dailyTotal >= 5086026m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-064: additional verification; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 249436m && amount < 394281m && dailyTotal >= 7061632m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-065: reconciliation review; indicative fee 9.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 445522m && amount < 1224463m && dailyTotal >= 3919875m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-066: manual review; indicative fee 2.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 805299m && amount < 1082636m && dailyTotal >= 2435970m && riskScore >= 33 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-067: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 77907m && amount < 662146m && dailyTotal >= 8735363m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-068: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 531915m && amount < 805311m && dailyTotal >= 3166015m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-069: daily limit review; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 784959m && amount < 828937m && dailyTotal >= 2060156m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-070: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 853942m && amount < 1410233m && dailyTotal >= 2404528m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-071: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 358912m && amount < 958562m && dailyTotal >= 5722919m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-072: reconciliation review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 522781m && amount < 1360552m && dailyTotal >= 4841020m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-073: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 314095m && amount < 349155m && dailyTotal >= 5018876m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-074: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 46370m && amount < 794862m && dailyTotal >= 1865202m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-075: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 534277m && amount < 1040707m && dailyTotal >= 1600704m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-076: daily limit review; indicative fee 2.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 561389m && amount < 826555m && dailyTotal >= 6066843m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-077: settlement hold; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 107169m && amount < 579039m && dailyTotal >= 4349645m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-078: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 502248m && amount < 678338m && dailyTotal >= 3915549m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-079: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 43561m && amount < 257577m && dailyTotal >= 8511645m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-080: daily limit review; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 235038m && amount < 235987m && dailyTotal >= 3827739m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-081: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 542770m && amount < 1232558m && dailyTotal >= 4865350m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-082: fee exception; indicative fee 0.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 155751m && amount < 976812m && dailyTotal >= 7948026m && riskScore >= 73 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-083: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 256396m && amount < 658774m && dailyTotal >= 2268146m && riskScore >= 15 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-084: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 519718m && amount < 803540m && dailyTotal >= 4092386m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-085: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 256068m && amount < 953352m && dailyTotal >= 731604m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-086: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 574177m && amount < 757146m && dailyTotal >= 5574666m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-087: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 207165m && amount < 583456m && dailyTotal >= 3780662m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-088: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 73607m && amount < 301955m && dailyTotal >= 230346m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-089: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 426553m && amount < 635379m && dailyTotal >= 8273328m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00139-090: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 518015m && amount < 801237m && dailyTotal >= 4362002m && riskScore >= 42 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-091: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 193171m && amount < 991947m && dailyTotal >= 5796944m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-092: reconciliation review; indicative fee 2.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 510197m && amount < 511365m && dailyTotal >= 2890278m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-093: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 277501m && amount < 1036089m && dailyTotal >= 2893639m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-094: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 689406m && amount < 840739m && dailyTotal >= 7285447m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-095: daily limit review; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 861828m && amount < 1435929m && dailyTotal >= 288337m && riskScore >= 85 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00139-096: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 638103m && amount < 1377272m && dailyTotal >= 6171657m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00139-097: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 297165m && amount < 316423m && dailyTotal >= 6556757m && riskScore >= 28 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00139-098: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 123143m && amount < 342937m && dailyTotal >= 3562398m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00139-099: additional verification; indicative fee 7.69 MYR");
            }
            return findings;
        }
    }
}
