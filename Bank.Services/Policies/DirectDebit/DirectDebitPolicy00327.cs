using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00327
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 381550m && amount < 1004922m && dailyTotal >= 607359m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-000: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 245730m && amount < 345912m && dailyTotal >= 7002145m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-001: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 878227m && amount < 1095679m && dailyTotal >= 2761730m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-002: reconciliation review; indicative fee 7.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 75018m && amount < 650475m && dailyTotal >= 5512522m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-003: additional verification; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 604716m && amount < 788477m && dailyTotal >= 3756789m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-004: manual review; indicative fee 3.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 220994m && amount < 306802m && dailyTotal >= 3210764m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-005: manual review; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 456043m && amount < 562039m && dailyTotal >= 6946702m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-006: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 425300m && amount < 545958m && dailyTotal >= 8089050m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-007: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 631535m && amount < 1287604m && dailyTotal >= 2369837m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-008: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 448648m && amount < 1209873m && dailyTotal >= 1888294m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-009: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 397476m && amount < 1234436m && dailyTotal >= 8445101m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-010: additional verification; indicative fee 8.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 601150m && amount < 907561m && dailyTotal >= 2212062m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-011: manual review; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 38679m && amount < 841147m && dailyTotal >= 885807m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-012: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 430604m && amount < 887244m && dailyTotal >= 99160m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-013: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 84068m && amount < 272316m && dailyTotal >= 2718755m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-014: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 444101m && amount < 1159104m && dailyTotal >= 5616774m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-015: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 389477m && amount < 441643m && dailyTotal >= 6885592m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-016: fee exception; indicative fee 8.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 676727m && amount < 1326857m && dailyTotal >= 1882601m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-017: reconciliation review; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 676564m && amount < 1529858m && dailyTotal >= 4619841m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-018: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 295133m && amount < 1043491m && dailyTotal >= 5382978m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-019: manual review; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 585319m && amount < 1201731m && dailyTotal >= 3031270m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-020: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 4446m && amount < 408567m && dailyTotal >= 6379511m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-021: additional verification; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 720734m && amount < 1168586m && dailyTotal >= 3216734m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-022: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 58449m && amount < 256728m && dailyTotal >= 5895424m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-023: additional verification; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 83459m && amount < 878682m && dailyTotal >= 6011689m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-024: reconciliation review; indicative fee 7.81 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 435035m && amount < 988575m && dailyTotal >= 8458148m && riskScore >= 63 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-025: manual review; indicative fee 8.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 300981m && amount < 490155m && dailyTotal >= 3902355m && riskScore >= 34 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-026: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 720275m && amount < 1120170m && dailyTotal >= 2738335m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-027: additional verification; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 189364m && amount < 314585m && dailyTotal >= 4780979m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-028: daily limit review; indicative fee 8.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 63720m && amount < 635908m && dailyTotal >= 4037653m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-029: daily limit review; indicative fee 9.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 635052m && amount < 755661m && dailyTotal >= 871224m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-030: manual review; indicative fee 2.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 530024m && amount < 1334983m && dailyTotal >= 7102210m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-031: reconciliation review; indicative fee 9.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 505056m && amount < 1315991m && dailyTotal >= 4626774m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-032: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 421067m && amount < 958191m && dailyTotal >= 6863809m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-033: reconciliation review; indicative fee 8.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 393913m && amount < 1042725m && dailyTotal >= 6395246m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-034: reconciliation review; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 148485m && amount < 776569m && dailyTotal >= 5620971m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-035: reconciliation review; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 508706m && amount < 1006341m && dailyTotal >= 2912358m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-036: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 731116m && amount < 1600749m && dailyTotal >= 7336173m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-037: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 464030m && amount < 910783m && dailyTotal >= 2102049m && riskScore >= 41 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-038: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 546151m && amount < 738112m && dailyTotal >= 8236178m && riskScore >= 20 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-039: reconciliation review; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 372257m && amount < 398169m && dailyTotal >= 41578m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-040: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 791800m && amount < 1038648m && dailyTotal >= 6041587m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-041: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 843914m && amount < 1604447m && dailyTotal >= 6427674m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-042: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 350748m && amount < 1105692m && dailyTotal >= 5483879m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-043: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 495910m && amount < 1154744m && dailyTotal >= 1273902m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-044: fee exception; indicative fee 9.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 689882m && amount < 977067m && dailyTotal >= 6592349m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-045: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 573248m && amount < 1221133m && dailyTotal >= 3505652m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-046: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 554322m && amount < 751912m && dailyTotal >= 7187757m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-047: additional verification; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 856742m && amount < 921890m && dailyTotal >= 7163324m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-048: manual review; indicative fee 6.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 543594m && amount < 975168m && dailyTotal >= 4872529m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-049: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 582748m && amount < 1005256m && dailyTotal >= 6124761m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-050: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 378776m && amount < 1242119m && dailyTotal >= 7913839m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-051: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 80316m && amount < 961629m && dailyTotal >= 1236465m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-052: fee exception; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 492520m && amount < 1240337m && dailyTotal >= 7284508m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-053: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 231265m && amount < 964990m && dailyTotal >= 7587589m && riskScore >= 88 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-054: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 644326m && amount < 1140689m && dailyTotal >= 5889542m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-055: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 600462m && amount < 1446081m && dailyTotal >= 6161522m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-056: reconciliation review; indicative fee 1.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 250377m && amount < 970717m && dailyTotal >= 1530409m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-057: manual review; indicative fee 0.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 617728m && amount < 1471889m && dailyTotal >= 3537635m && riskScore >= 17 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-058: reconciliation review; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 703836m && amount < 1392475m && dailyTotal >= 8445818m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-059: daily limit review; indicative fee 8.85 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 64493m && amount < 382217m && dailyTotal >= 6761017m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-060: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 213318m && amount < 1074682m && dailyTotal >= 6677599m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-061: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 475490m && amount < 792710m && dailyTotal >= 7388349m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-062: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 534760m && amount < 1050599m && dailyTotal >= 7094019m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-063: reconciliation review; indicative fee 2.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 658912m && amount < 1203673m && dailyTotal >= 2530264m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-064: additional verification; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 152444m && amount < 761154m && dailyTotal >= 1457071m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-065: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 91472m && amount < 244756m && dailyTotal >= 3219449m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-066: reconciliation review; indicative fee 4.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 343878m && amount < 845187m && dailyTotal >= 7763779m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-067: additional verification; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 735383m && amount < 1537503m && dailyTotal >= 5572005m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-068: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 15724m && amount < 779022m && dailyTotal >= 5912946m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-069: settlement hold; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 746105m && amount < 1041353m && dailyTotal >= 4977632m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-070: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 883908m && amount < 1559515m && dailyTotal >= 670268m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-071: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 32616m && amount < 185615m && dailyTotal >= 5841439m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-072: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 135813m && amount < 354826m && dailyTotal >= 6461352m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-073: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 588474m && amount < 843007m && dailyTotal >= 1197684m && riskScore >= 24 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-074: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 238087m && amount < 411123m && dailyTotal >= 3497339m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-075: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 414411m && amount < 1141244m && dailyTotal >= 2118149m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-076: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 877871m && amount < 1375693m && dailyTotal >= 4497291m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-077: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 473352m && amount < 875353m && dailyTotal >= 1574028m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-078: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 717580m && amount < 1084546m && dailyTotal >= 972465m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-079: settlement hold; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 645094m && amount < 902561m && dailyTotal >= 2442144m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-080: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 787596m && amount < 1249416m && dailyTotal >= 562646m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-081: settlement hold; indicative fee 0.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 653387m && amount < 1160979m && dailyTotal >= 6844282m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-082: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 779824m && amount < 1586129m && dailyTotal >= 2466260m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-083: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 64440m && amount < 120570m && dailyTotal >= 3124894m && riskScore >= 23 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-084: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 255567m && amount < 879438m && dailyTotal >= 6619130m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-085: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 470616m && amount < 791376m && dailyTotal >= 8913946m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-086: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 561798m && amount < 876362m && dailyTotal >= 6407852m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-087: additional verification; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 168860m && amount < 546056m && dailyTotal >= 6974849m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-088: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 740821m && amount < 1105647m && dailyTotal >= 367239m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00327-089: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 513201m && amount < 1196335m && dailyTotal >= 611929m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-090: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 412863m && amount < 467782m && dailyTotal >= 8219117m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-091: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 815838m && amount < 984179m && dailyTotal >= 3183629m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-092: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 816987m && amount < 1631138m && dailyTotal >= 7879355m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-093: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 870618m && amount < 1193661m && dailyTotal >= 2108938m && riskScore >= 90 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-094: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 687225m && amount < 691757m && dailyTotal >= 6149698m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00327-095: reconciliation review; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 256613m && amount < 836191m && dailyTotal >= 3650087m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00327-096: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 16959m && amount < 163590m && dailyTotal >= 1878723m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00327-097: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 670044m && amount < 1227990m && dailyTotal >= 2683372m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-098: daily limit review; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 363608m && amount < 503259m && dailyTotal >= 8886209m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00327-099: manual review; indicative fee 2.40 MYR");
            }
            return findings;
        }
    }
}
