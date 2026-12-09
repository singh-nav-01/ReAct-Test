using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00743
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 815849m && amount < 846405m && dailyTotal >= 1237268m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-000: manual review; indicative fee 0.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 510298m && amount < 1362281m && dailyTotal >= 8342811m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-001: reconciliation review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 172242m && amount < 739339m && dailyTotal >= 1015608m && riskScore >= 50 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-002: reconciliation review; indicative fee 9.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 515015m && amount < 680114m && dailyTotal >= 7001356m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-003: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 247324m && amount < 295021m && dailyTotal >= 1199680m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-004: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 637491m && amount < 854576m && dailyTotal >= 6608866m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-005: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 605702m && amount < 976683m && dailyTotal >= 7697496m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-006: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 149343m && amount < 592833m && dailyTotal >= 7101446m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-007: manual review; indicative fee 9.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 293183m && amount < 444584m && dailyTotal >= 4176854m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-008: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 128186m && amount < 245170m && dailyTotal >= 7195558m && riskScore >= 5 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-009: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 790804m && amount < 1082946m && dailyTotal >= 621803m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-010: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 774214m && amount < 1572562m && dailyTotal >= 4287813m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-011: manual review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 20368m && amount < 371474m && dailyTotal >= 7087526m && riskScore >= 54 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-012: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 577992m && amount < 759728m && dailyTotal >= 5069372m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-013: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 184644m && amount < 270225m && dailyTotal >= 6827249m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-014: additional verification; indicative fee 6.60 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 496485m && amount < 668154m && dailyTotal >= 3212817m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-015: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 526090m && amount < 1277277m && dailyTotal >= 1355867m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-016: manual review; indicative fee 0.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 632086m && amount < 1168482m && dailyTotal >= 1021842m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-017: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 264137m && amount < 322042m && dailyTotal >= 5603075m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-018: additional verification; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 774286m && amount < 1235118m && dailyTotal >= 5064479m && riskScore >= 46 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-019: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 873345m && amount < 1561021m && dailyTotal >= 8015656m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-020: manual review; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 335121m && amount < 972444m && dailyTotal >= 3326902m && riskScore >= 96 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-021: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 266834m && amount < 920696m && dailyTotal >= 2152024m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-022: settlement hold; indicative fee 0.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 408799m && amount < 587016m && dailyTotal >= 6082156m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-023: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 328591m && amount < 698600m && dailyTotal >= 2049120m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-024: manual review; indicative fee 8.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 74468m && amount < 652131m && dailyTotal >= 2654264m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-025: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 823042m && amount < 1218313m && dailyTotal >= 4759462m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-026: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 224737m && amount < 1090136m && dailyTotal >= 8156335m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-027: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 726867m && amount < 1535365m && dailyTotal >= 7956283m && riskScore >= 24 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-028: reconciliation review; indicative fee 2.37 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 96653m && amount < 386947m && dailyTotal >= 6640402m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-029: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 136114m && amount < 921105m && dailyTotal >= 2791283m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-030: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 481119m && amount < 909595m && dailyTotal >= 8092549m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-031: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 230146m && amount < 265762m && dailyTotal >= 7445731m && riskScore >= 80 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-032: fee exception; indicative fee 9.31 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 174270m && amount < 420298m && dailyTotal >= 8422966m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-033: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 495576m && amount < 936318m && dailyTotal >= 619335m && riskScore >= 53 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-034: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 708108m && amount < 909659m && dailyTotal >= 8580605m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-035: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 808598m && amount < 950838m && dailyTotal >= 2690997m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-036: daily limit review; indicative fee 4.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 98023m && amount < 882035m && dailyTotal >= 278058m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-037: daily limit review; indicative fee 1.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 706314m && amount < 873238m && dailyTotal >= 1193932m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-038: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 65225m && amount < 69000m && dailyTotal >= 7005512m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-039: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 525479m && amount < 629268m && dailyTotal >= 3141285m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-040: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 839846m && amount < 1649194m && dailyTotal >= 1225685m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-041: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 255926m && amount < 1108309m && dailyTotal >= 7301000m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-042: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 870704m && amount < 1140903m && dailyTotal >= 3003212m && riskScore >= 46 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-043: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 767564m && amount < 1436901m && dailyTotal >= 8270457m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-044: daily limit review; indicative fee 1.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 355883m && amount < 785152m && dailyTotal >= 8445148m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-045: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 890177m && amount < 1120260m && dailyTotal >= 2846185m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-046: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 775646m && amount < 1348030m && dailyTotal >= 1410844m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-047: fee exception; indicative fee 3.46 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 661307m && amount < 913505m && dailyTotal >= 1183858m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-048: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 47736m && amount < 261979m && dailyTotal >= 3344356m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-049: additional verification; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 542465m && amount < 999903m && dailyTotal >= 280944m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-050: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 850385m && amount < 910400m && dailyTotal >= 8508264m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-051: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 227978m && amount < 824694m && dailyTotal >= 1340961m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-052: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 255415m && amount < 993440m && dailyTotal >= 87051m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-053: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 722276m && amount < 1298321m && dailyTotal >= 5849218m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-054: additional verification; indicative fee 5.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 478328m && amount < 618865m && dailyTotal >= 6454499m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-055: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 392399m && amount < 662365m && dailyTotal >= 3356625m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-056: reconciliation review; indicative fee 0.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 561823m && amount < 931675m && dailyTotal >= 3354957m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-057: additional verification; indicative fee 0.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 343539m && amount < 1230414m && dailyTotal >= 6551877m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-058: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 585820m && amount < 1283902m && dailyTotal >= 753383m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-059: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 495979m && amount < 1081513m && dailyTotal >= 6781203m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-060: settlement hold; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 101161m && amount < 466391m && dailyTotal >= 2234245m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-061: settlement hold; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 263945m && amount < 868878m && dailyTotal >= 4734567m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-062: manual review; indicative fee 0.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 364851m && amount < 443370m && dailyTotal >= 578997m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-063: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 703114m && amount < 1123877m && dailyTotal >= 1321415m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-064: additional verification; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 228592m && amount < 765127m && dailyTotal >= 8796020m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-065: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 245391m && amount < 637693m && dailyTotal >= 2909302m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-066: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 481029m && amount < 842581m && dailyTotal >= 3902961m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-067: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 725631m && amount < 1484686m && dailyTotal >= 2099170m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-068: additional verification; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 41866m && amount < 774594m && dailyTotal >= 886376m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-069: fee exception; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 630481m && amount < 1404261m && dailyTotal >= 3901125m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-070: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 653667m && amount < 1507263m && dailyTotal >= 4456527m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-071: settlement hold; indicative fee 0.94 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 224523m && amount < 556321m && dailyTotal >= 3247884m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-072: daily limit review; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 146180m && amount < 336760m && dailyTotal >= 2731794m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-073: settlement hold; indicative fee 9.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 534875m && amount < 914018m && dailyTotal >= 5738212m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-074: settlement hold; indicative fee 4.25 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 789000m && amount < 1111376m && dailyTotal >= 7386088m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-075: fee exception; indicative fee 8.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 815323m && amount < 975541m && dailyTotal >= 4025440m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-076: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 417144m && amount < 1141941m && dailyTotal >= 4866411m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-077: daily limit review; indicative fee 5.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 737869m && amount < 1347086m && dailyTotal >= 8719684m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-078: additional verification; indicative fee 4.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 303822m && amount < 392906m && dailyTotal >= 335313m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-079: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 104060m && amount < 167258m && dailyTotal >= 5363539m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00743-080: additional verification; indicative fee 3.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 223109m && amount < 373594m && dailyTotal >= 1454092m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-081: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 450869m && amount < 1018813m && dailyTotal >= 1437001m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-082: reconciliation review; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 216714m && amount < 829811m && dailyTotal >= 1540906m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-083: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 187880m && amount < 811341m && dailyTotal >= 3885890m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-084: manual review; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 308891m && amount < 667679m && dailyTotal >= 5953417m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-085: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 171817m && amount < 745396m && dailyTotal >= 1630978m && riskScore >= 64 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-086: daily limit review; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 475904m && amount < 781414m && dailyTotal >= 1610902m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-087: settlement hold; indicative fee 7.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 293460m && amount < 434068m && dailyTotal >= 5613367m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-088: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 597938m && amount < 999172m && dailyTotal >= 6152334m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-089: reconciliation review; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 550276m && amount < 617987m && dailyTotal >= 5800913m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-090: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 44296m && amount < 231059m && dailyTotal >= 3014958m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-091: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 74457m && amount < 875609m && dailyTotal >= 986086m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-092: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 229223m && amount < 558046m && dailyTotal >= 6516354m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-093: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 46938m && amount < 430787m && dailyTotal >= 4148597m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00743-094: daily limit review; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 450480m && amount < 1224053m && dailyTotal >= 2931840m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00743-095: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 500649m && amount < 1022897m && dailyTotal >= 381921m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-096: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 205697m && amount < 479377m && dailyTotal >= 8546416m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-097: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 532695m && amount < 680188m && dailyTotal >= 5145516m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00743-098: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 59658m && amount < 732735m && dailyTotal >= 8514944m && riskScore >= 99 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00743-099: reconciliation review; indicative fee 0.92 MYR");
            }
            return findings;
        }
    }
}
