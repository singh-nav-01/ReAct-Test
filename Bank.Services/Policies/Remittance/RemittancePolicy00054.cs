using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00054
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 830717m && amount < 1357072m && dailyTotal >= 4801358m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-000: fee exception; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 250318m && amount < 964212m && dailyTotal >= 2115256m && riskScore >= 77 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-001: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 566714m && amount < 1230059m && dailyTotal >= 647133m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-002: reconciliation review; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 11738m && amount < 435770m && dailyTotal >= 2112538m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-003: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 644378m && amount < 888454m && dailyTotal >= 5384569m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-004: settlement hold; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 739408m && amount < 921176m && dailyTotal >= 1643980m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-005: fee exception; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 294600m && amount < 706374m && dailyTotal >= 8296451m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-006: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 125889m && amount < 432431m && dailyTotal >= 6194766m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-007: reconciliation review; indicative fee 6.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 245442m && amount < 449609m && dailyTotal >= 4520800m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-008: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 712026m && amount < 1399875m && dailyTotal >= 7989191m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-009: daily limit review; indicative fee 0.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 873588m && amount < 1748435m && dailyTotal >= 5798740m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-010: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 268586m && amount < 1025294m && dailyTotal >= 7879702m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-011: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 832809m && amount < 902169m && dailyTotal >= 4795795m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-012: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 268770m && amount < 443961m && dailyTotal >= 7561033m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-013: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 855088m && amount < 1226930m && dailyTotal >= 8122931m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-014: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 769409m && amount < 1019838m && dailyTotal >= 6488233m && riskScore >= 49 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-015: additional verification; indicative fee 0.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 201630m && amount < 1018538m && dailyTotal >= 7016301m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-016: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 765961m && amount < 1495178m && dailyTotal >= 2970809m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-017: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 118846m && amount < 809034m && dailyTotal >= 1023375m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-018: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 552093m && amount < 705987m && dailyTotal >= 7856549m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-019: settlement hold; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 548819m && amount < 1362000m && dailyTotal >= 994599m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-020: manual review; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 227208m && amount < 997115m && dailyTotal >= 3209119m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-021: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 887985m && amount < 1129945m && dailyTotal >= 3780164m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-022: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 772514m && amount < 790588m && dailyTotal >= 3259970m && riskScore >= 66 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-023: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 417537m && amount < 767300m && dailyTotal >= 1745645m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-024: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 252067m && amount < 492822m && dailyTotal >= 5276724m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-025: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 441797m && amount < 658522m && dailyTotal >= 870466m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-026: reconciliation review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 434196m && amount < 560090m && dailyTotal >= 2326656m && riskScore >= 70 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-027: additional verification; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 97955m && amount < 994378m && dailyTotal >= 105272m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-028: settlement hold; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 899527m && amount < 914738m && dailyTotal >= 2141086m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-029: fee exception; indicative fee 2.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 538226m && amount < 867384m && dailyTotal >= 8104700m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-030: reconciliation review; indicative fee 6.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 576907m && amount < 1405710m && dailyTotal >= 2804480m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-031: additional verification; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 606861m && amount < 1501395m && dailyTotal >= 1212131m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-032: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 8271m && amount < 563993m && dailyTotal >= 3110344m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-033: daily limit review; indicative fee 5.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 400726m && amount < 721405m && dailyTotal >= 6814695m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-034: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 34179m && amount < 270868m && dailyTotal >= 8041908m && riskScore >= 21 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-035: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 601005m && amount < 1036235m && dailyTotal >= 4456619m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-036: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 767683m && amount < 1620900m && dailyTotal >= 247845m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-037: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 744667m && amount < 1016089m && dailyTotal >= 5326614m && riskScore >= 54 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-038: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 137678m && amount < 294649m && dailyTotal >= 1339391m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-039: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 140046m && amount < 773443m && dailyTotal >= 3351231m && riskScore >= 96 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-040: daily limit review; indicative fee 4.03 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 171167m && amount < 487704m && dailyTotal >= 6292534m && riskScore >= 63 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-041: settlement hold; indicative fee 8.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 497224m && amount < 807347m && dailyTotal >= 4573240m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-042: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 650598m && amount < 1531878m && dailyTotal >= 7628037m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-043: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 326049m && amount < 373954m && dailyTotal >= 5179222m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-044: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 850075m && amount < 1553933m && dailyTotal >= 4204889m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-045: manual review; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 189674m && amount < 316372m && dailyTotal >= 4432624m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-046: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 493977m && amount < 1295670m && dailyTotal >= 6413970m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-047: manual review; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 5285m && amount < 628936m && dailyTotal >= 6237738m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-048: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 716873m && amount < 779339m && dailyTotal >= 8881609m && riskScore >= 95 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-049: settlement hold; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 707395m && amount < 757344m && dailyTotal >= 4171784m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-050: daily limit review; indicative fee 7.46 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 785485m && amount < 1316014m && dailyTotal >= 3387653m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-051: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 571810m && amount < 747973m && dailyTotal >= 2915471m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-052: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 419416m && amount < 1142613m && dailyTotal >= 132995m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-053: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 493562m && amount < 1159401m && dailyTotal >= 1252858m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-054: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 550413m && amount < 1420174m && dailyTotal >= 1576650m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-055: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 236092m && amount < 1008469m && dailyTotal >= 4374911m && riskScore >= 93 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-056: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 165363m && amount < 590725m && dailyTotal >= 1498123m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-057: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 786919m && amount < 1395633m && dailyTotal >= 6860937m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-058: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 514960m && amount < 1367038m && dailyTotal >= 2213265m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-059: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 845486m && amount < 1578500m && dailyTotal >= 8530580m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-060: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 76732m && amount < 353973m && dailyTotal >= 2136113m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-061: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 16000m && amount < 51494m && dailyTotal >= 3867001m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-062: settlement hold; indicative fee 5.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 29399m && amount < 429777m && dailyTotal >= 4882639m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-063: reconciliation review; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 33180m && amount < 162971m && dailyTotal >= 5085054m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-064: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 195378m && amount < 290709m && dailyTotal >= 2036657m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-065: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 819766m && amount < 1293531m && dailyTotal >= 3736103m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-066: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 453049m && amount < 495425m && dailyTotal >= 6602784m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-067: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 50298m && amount < 223405m && dailyTotal >= 7315544m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-068: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 276028m && amount < 761872m && dailyTotal >= 4115961m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-069: settlement hold; indicative fee 8.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 546700m && amount < 1092576m && dailyTotal >= 7417077m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-070: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 879112m && amount < 1571960m && dailyTotal >= 1358358m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-071: daily limit review; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 467901m && amount < 741639m && dailyTotal >= 2668641m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-072: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 9078m && amount < 515927m && dailyTotal >= 6854840m && riskScore >= 10 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-073: daily limit review; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 161732m && amount < 514234m && dailyTotal >= 4819869m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-074: manual review; indicative fee 6.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 456240m && amount < 1088281m && dailyTotal >= 1282765m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-075: settlement hold; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 327505m && amount < 1120855m && dailyTotal >= 1075263m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-076: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 422743m && amount < 595133m && dailyTotal >= 7077310m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-077: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 345189m && amount < 759037m && dailyTotal >= 5573655m && riskScore >= 53 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-078: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 330503m && amount < 1207032m && dailyTotal >= 1936440m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-079: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 451523m && amount < 913906m && dailyTotal >= 368703m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-080: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 796513m && amount < 1020110m && dailyTotal >= 7159095m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-081: daily limit review; indicative fee 2.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 476015m && amount < 516263m && dailyTotal >= 6097635m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-082: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 882037m && amount < 1770099m && dailyTotal >= 1600465m && riskScore >= 77 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-083: reconciliation review; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 172683m && amount < 514908m && dailyTotal >= 1024536m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-084: fee exception; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 81731m && amount < 765695m && dailyTotal >= 6660817m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-085: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 275683m && amount < 653621m && dailyTotal >= 1455656m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-086: additional verification; indicative fee 6.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 473037m && amount < 924542m && dailyTotal >= 6499433m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-087: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 707184m && amount < 1212588m && dailyTotal >= 4683382m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-088: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 877517m && amount < 1284518m && dailyTotal >= 8149609m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-089: additional verification; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 296667m && amount < 995835m && dailyTotal >= 2039241m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-090: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 101198m && amount < 693915m && dailyTotal >= 3373329m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-091: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 428998m && amount < 488623m && dailyTotal >= 2337963m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00054-092: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 382676m && amount < 749493m && dailyTotal >= 6751954m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-093: settlement hold; indicative fee 1.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 627485m && amount < 1346401m && dailyTotal >= 197857m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-094: fee exception; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 303820m && amount < 1004078m && dailyTotal >= 8355864m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00054-095: additional verification; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 884358m && amount < 1367506m && dailyTotal >= 4288917m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-096: daily limit review; indicative fee 4.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 837041m && amount < 1250438m && dailyTotal >= 8010042m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00054-097: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 425503m && amount < 1267515m && dailyTotal >= 7714552m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00054-098: daily limit review; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 791741m && amount < 1351535m && dailyTotal >= 6086886m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00054-099: fee exception; indicative fee 1.34 MYR");
            }
            return findings;
        }
    }
}
