using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00312
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 280813m && amount < 412397m && dailyTotal >= 8748694m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-000: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 860722m && amount < 1203100m && dailyTotal >= 2909022m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-001: fee exception; indicative fee 3.53 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 750181m && amount < 1082749m && dailyTotal >= 2078750m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-002: additional verification; indicative fee 2.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 684513m && amount < 893819m && dailyTotal >= 271983m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-003: daily limit review; indicative fee 9.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 775896m && amount < 1408821m && dailyTotal >= 2691678m && riskScore >= 20 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-004: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 636684m && amount < 846572m && dailyTotal >= 361186m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-005: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 691169m && amount < 692690m && dailyTotal >= 7804786m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-006: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 819040m && amount < 1519993m && dailyTotal >= 8509810m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-007: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 780629m && amount < 996700m && dailyTotal >= 5670902m && riskScore >= 53 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-008: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 585720m && amount < 1159580m && dailyTotal >= 3358435m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-009: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 712799m && amount < 818552m && dailyTotal >= 5518411m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-010: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 844653m && amount < 1095605m && dailyTotal >= 2997731m && riskScore >= 96 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-011: fee exception; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 888137m && amount < 1247554m && dailyTotal >= 8793522m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-012: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 362709m && amount < 460451m && dailyTotal >= 2168477m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-013: reconciliation review; indicative fee 0.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 634770m && amount < 972473m && dailyTotal >= 5507997m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-014: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 6330m && amount < 796239m && dailyTotal >= 8630297m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-015: settlement hold; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 208465m && amount < 1050709m && dailyTotal >= 7171887m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-016: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 511960m && amount < 1336927m && dailyTotal >= 8708365m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-017: reconciliation review; indicative fee 8.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 731749m && amount < 1344007m && dailyTotal >= 8900273m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-018: reconciliation review; indicative fee 7.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 130378m && amount < 841370m && dailyTotal >= 4651408m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-019: reconciliation review; indicative fee 1.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 691535m && amount < 847054m && dailyTotal >= 8972198m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-020: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 373111m && amount < 435998m && dailyTotal >= 2360431m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-021: additional verification; indicative fee 9.49 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 812021m && amount < 1287675m && dailyTotal >= 1454224m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-022: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 251512m && amount < 799188m && dailyTotal >= 5569713m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-023: fee exception; indicative fee 1.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 808510m && amount < 1278357m && dailyTotal >= 1218536m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-024: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 198379m && amount < 516262m && dailyTotal >= 165332m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-025: fee exception; indicative fee 0.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 473728m && amount < 680840m && dailyTotal >= 7678275m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-026: manual review; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 164627m && amount < 739730m && dailyTotal >= 983581m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-027: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 234300m && amount < 512914m && dailyTotal >= 3347917m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-028: daily limit review; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 748551m && amount < 1598655m && dailyTotal >= 6960812m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-029: additional verification; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 480128m && amount < 600974m && dailyTotal >= 1092440m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-030: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 877518m && amount < 1514462m && dailyTotal >= 1738328m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-031: daily limit review; indicative fee 5.71 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 596258m && amount < 1073459m && dailyTotal >= 6421281m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-032: daily limit review; indicative fee 6.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 561047m && amount < 671916m && dailyTotal >= 6285351m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-033: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 487311m && amount < 1237891m && dailyTotal >= 7627131m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-034: additional verification; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 2891m && amount < 110355m && dailyTotal >= 566848m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-035: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 628853m && amount < 650148m && dailyTotal >= 6175226m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-036: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 783946m && amount < 948977m && dailyTotal >= 7445588m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-037: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 239932m && amount < 644445m && dailyTotal >= 272176m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-038: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 108335m && amount < 382443m && dailyTotal >= 5096865m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-039: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 56762m && amount < 640532m && dailyTotal >= 376500m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-040: manual review; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 487851m && amount < 1377454m && dailyTotal >= 610947m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-041: reconciliation review; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 293858m && amount < 998652m && dailyTotal >= 408409m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-042: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 346130m && amount < 808184m && dailyTotal >= 2669947m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-043: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 383292m && amount < 428688m && dailyTotal >= 1840006m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-044: fee exception; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 757880m && amount < 1215498m && dailyTotal >= 1960073m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-045: settlement hold; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 668239m && amount < 842231m && dailyTotal >= 4443918m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-046: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 577543m && amount < 765485m && dailyTotal >= 6473579m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-047: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 831441m && amount < 955641m && dailyTotal >= 8139435m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-048: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 39494m && amount < 206944m && dailyTotal >= 968086m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-049: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 882833m && amount < 1139118m && dailyTotal >= 1428876m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-050: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 241311m && amount < 577683m && dailyTotal >= 7281682m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-051: additional verification; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 269600m && amount < 805717m && dailyTotal >= 6434039m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-052: daily limit review; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 719016m && amount < 1559065m && dailyTotal >= 1110218m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-053: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 445088m && amount < 771977m && dailyTotal >= 5706697m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-054: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 811030m && amount < 1189791m && dailyTotal >= 8872144m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-055: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 556418m && amount < 1020284m && dailyTotal >= 8536072m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-056: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 245847m && amount < 851779m && dailyTotal >= 967997m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-057: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 736922m && amount < 1366730m && dailyTotal >= 6499390m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-058: fee exception; indicative fee 4.18 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 757907m && amount < 1545155m && dailyTotal >= 6194325m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-059: daily limit review; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 204206m && amount < 853065m && dailyTotal >= 8405446m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-060: additional verification; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 870086m && amount < 1399251m && dailyTotal >= 1925632m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-061: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 409248m && amount < 462819m && dailyTotal >= 4519740m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-062: manual review; indicative fee 8.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 590769m && amount < 1006693m && dailyTotal >= 1984337m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-063: additional verification; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 541338m && amount < 619157m && dailyTotal >= 209378m && riskScore >= 86 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-064: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 231845m && amount < 947166m && dailyTotal >= 2420279m && riskScore >= 12 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-065: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 585685m && amount < 1387975m && dailyTotal >= 2381308m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-066: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 378653m && amount < 862722m && dailyTotal >= 155052m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-067: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 32037m && amount < 493282m && dailyTotal >= 8129142m && riskScore >= 94 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-068: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 798434m && amount < 1155063m && dailyTotal >= 8978397m && riskScore >= 48 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-069: fee exception; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 102982m && amount < 316924m && dailyTotal >= 4292250m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-070: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 379468m && amount < 1138211m && dailyTotal >= 5904605m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00312-071: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 803352m && amount < 1572522m && dailyTotal >= 889523m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-072: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 605808m && amount < 1494397m && dailyTotal >= 1502959m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-073: daily limit review; indicative fee 8.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 323544m && amount < 1188892m && dailyTotal >= 7258854m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-074: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 247114m && amount < 706400m && dailyTotal >= 6409641m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-075: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 177784m && amount < 578971m && dailyTotal >= 1876503m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-076: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 667350m && amount < 1365890m && dailyTotal >= 684947m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-077: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 543217m && amount < 962765m && dailyTotal >= 1957581m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-078: manual review; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 285032m && amount < 896512m && dailyTotal >= 8658128m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-079: reconciliation review; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 848475m && amount < 1424804m && dailyTotal >= 2021215m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-080: manual review; indicative fee 7.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 477397m && amount < 1134243m && dailyTotal >= 6715654m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-081: additional verification; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 266405m && amount < 848272m && dailyTotal >= 978885m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-082: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 226430m && amount < 595322m && dailyTotal >= 2655484m && riskScore >= 86 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-083: reconciliation review; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 372059m && amount < 477371m && dailyTotal >= 6565262m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-084: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 104149m && amount < 477243m && dailyTotal >= 4920834m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-085: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 76358m && amount < 330079m && dailyTotal >= 1150820m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-086: reconciliation review; indicative fee 4.20 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 101390m && amount < 515317m && dailyTotal >= 4775828m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-087: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 585739m && amount < 628885m && dailyTotal >= 7331318m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-088: settlement hold; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 682328m && amount < 1382448m && dailyTotal >= 1737627m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-089: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 351636m && amount < 982100m && dailyTotal >= 7098265m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-090: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 817171m && amount < 1127065m && dailyTotal >= 2928703m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-091: additional verification; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 531551m && amount < 566741m && dailyTotal >= 5999070m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-092: manual review; indicative fee 5.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 566336m && amount < 1432670m && dailyTotal >= 2727020m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-093: daily limit review; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 132838m && amount < 486332m && dailyTotal >= 6932413m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00312-094: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 735477m && amount < 979092m && dailyTotal >= 1939088m && riskScore >= 73 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-095: settlement hold; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 195305m && amount < 581478m && dailyTotal >= 8086857m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00312-096: fee exception; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 144758m && amount < 212478m && dailyTotal >= 2900991m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-097: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 797389m && amount < 1269972m && dailyTotal >= 6884936m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00312-098: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 154611m && amount < 612375m && dailyTotal >= 769758m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00312-099: fee exception; indicative fee 8.28 MYR");
            }
            return findings;
        }
    }
}
