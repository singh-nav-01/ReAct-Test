using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00422
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 629964m && amount < 1502847m && dailyTotal >= 6003387m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-000: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 176832m && amount < 476576m && dailyTotal >= 6350970m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-001: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 757728m && amount < 1360722m && dailyTotal >= 2898691m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-002: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 426487m && amount < 718086m && dailyTotal >= 245508m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-003: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 508184m && amount < 1150398m && dailyTotal >= 3400229m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-004: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 112880m && amount < 912303m && dailyTotal >= 32635m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-005: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 108136m && amount < 564941m && dailyTotal >= 4211952m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-006: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 809421m && amount < 1629362m && dailyTotal >= 2769668m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-007: additional verification; indicative fee 2.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 753745m && amount < 1090350m && dailyTotal >= 2723050m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-008: reconciliation review; indicative fee 7.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 287985m && amount < 1018161m && dailyTotal >= 8188221m && riskScore >= 80 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-009: reconciliation review; indicative fee 4.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 576823m && amount < 627820m && dailyTotal >= 5064222m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-010: settlement hold; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 549336m && amount < 1094862m && dailyTotal >= 7593059m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-011: manual review; indicative fee 5.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 143m && amount < 575588m && dailyTotal >= 27886m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-012: daily limit review; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 807032m && amount < 1628568m && dailyTotal >= 4549613m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-013: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 548250m && amount < 1023852m && dailyTotal >= 8441578m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-014: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 196191m && amount < 503926m && dailyTotal >= 2934182m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-015: manual review; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 3335m && amount < 185681m && dailyTotal >= 7082262m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-016: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 149070m && amount < 849751m && dailyTotal >= 5422329m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-017: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 7951m && amount < 818743m && dailyTotal >= 7806655m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-018: additional verification; indicative fee 5.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 542094m && amount < 1183779m && dailyTotal >= 2633167m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-019: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 121013m && amount < 133444m && dailyTotal >= 2345434m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-020: fee exception; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 780066m && amount < 1633538m && dailyTotal >= 6142556m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-021: daily limit review; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 380285m && amount < 750958m && dailyTotal >= 2828210m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-022: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 413290m && amount < 1169760m && dailyTotal >= 2252551m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-023: reconciliation review; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 553097m && amount < 1424982m && dailyTotal >= 7351574m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-024: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 813337m && amount < 851431m && dailyTotal >= 4545801m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-025: reconciliation review; indicative fee 6.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 72571m && amount < 719949m && dailyTotal >= 7179283m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-026: additional verification; indicative fee 9.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 210473m && amount < 477157m && dailyTotal >= 1368068m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-027: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 708069m && amount < 741663m && dailyTotal >= 1419353m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-028: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 413851m && amount < 1091522m && dailyTotal >= 6304060m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-029: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 290255m && amount < 378222m && dailyTotal >= 8859156m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-030: additional verification; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 386106m && amount < 1036580m && dailyTotal >= 4284623m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-031: fee exception; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 281902m && amount < 327459m && dailyTotal >= 7993493m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-032: daily limit review; indicative fee 5.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 319021m && amount < 1198790m && dailyTotal >= 7787798m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-033: settlement hold; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 503509m && amount < 869564m && dailyTotal >= 190233m && riskScore >= 44 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-034: fee exception; indicative fee 5.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 850804m && amount < 1693584m && dailyTotal >= 8440531m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-035: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 560422m && amount < 1460360m && dailyTotal >= 4871781m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-036: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 210297m && amount < 236996m && dailyTotal >= 4505404m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-037: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 567980m && amount < 1194519m && dailyTotal >= 3923342m && riskScore >= 23 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-038: daily limit review; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 508058m && amount < 1391608m && dailyTotal >= 2315640m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-039: daily limit review; indicative fee 6.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 11875m && amount < 582349m && dailyTotal >= 5254080m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-040: settlement hold; indicative fee 9.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 716553m && amount < 738689m && dailyTotal >= 1320446m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-041: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 217704m && amount < 679538m && dailyTotal >= 3456160m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-042: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 184747m && amount < 595191m && dailyTotal >= 6411392m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-043: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 336147m && amount < 1038265m && dailyTotal >= 5813497m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-044: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 277291m && amount < 506533m && dailyTotal >= 2617801m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-045: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 264000m && amount < 422075m && dailyTotal >= 1419727m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-046: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 306403m && amount < 1160889m && dailyTotal >= 4229913m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-047: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 303586m && amount < 355800m && dailyTotal >= 8086057m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-048: reconciliation review; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 423386m && amount < 864246m && dailyTotal >= 7172226m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-049: reconciliation review; indicative fee 8.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 584388m && amount < 1152155m && dailyTotal >= 6234655m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-050: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 815805m && amount < 1050182m && dailyTotal >= 1920356m && riskScore >= 29 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-051: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 18345m && amount < 718258m && dailyTotal >= 4311545m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-052: manual review; indicative fee 0.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 477039m && amount < 670064m && dailyTotal >= 2518140m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-053: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 358590m && amount < 753267m && dailyTotal >= 3115098m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-054: reconciliation review; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 398862m && amount < 535741m && dailyTotal >= 1641047m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-055: fee exception; indicative fee 7.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 16864m && amount < 539222m && dailyTotal >= 3060534m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-056: fee exception; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 832248m && amount < 1328869m && dailyTotal >= 4031942m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-057: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 818301m && amount < 1281140m && dailyTotal >= 7910331m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-058: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 399904m && amount < 682337m && dailyTotal >= 4849573m && riskScore >= 85 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-059: daily limit review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 568631m && amount < 1013308m && dailyTotal >= 3802818m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-060: settlement hold; indicative fee 0.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 173184m && amount < 871015m && dailyTotal >= 7901237m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-061: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 91452m && amount < 923690m && dailyTotal >= 4437557m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-062: fee exception; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 141841m && amount < 433531m && dailyTotal >= 7755970m && riskScore >= 53 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-063: settlement hold; indicative fee 4.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 220101m && amount < 313662m && dailyTotal >= 7014975m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-064: reconciliation review; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 818138m && amount < 1335247m && dailyTotal >= 1186270m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-065: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 320683m && amount < 941044m && dailyTotal >= 8087478m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-066: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 776074m && amount < 1451791m && dailyTotal >= 3064257m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-067: daily limit review; indicative fee 7.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 372381m && amount < 532608m && dailyTotal >= 5904043m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-068: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 87351m && amount < 678098m && dailyTotal >= 5304440m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-069: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 847084m && amount < 1305077m && dailyTotal >= 2941678m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-070: additional verification; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 86555m && amount < 562745m && dailyTotal >= 3759672m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-071: fee exception; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 326047m && amount < 838762m && dailyTotal >= 6106192m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-072: settlement hold; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 341666m && amount < 941037m && dailyTotal >= 4765577m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-073: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 611252m && amount < 933961m && dailyTotal >= 6522590m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-074: additional verification; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 253190m && amount < 913916m && dailyTotal >= 2161195m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-075: manual review; indicative fee 2.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 18477m && amount < 203013m && dailyTotal >= 7391010m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-076: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 604334m && amount < 778019m && dailyTotal >= 8657650m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-077: reconciliation review; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 453269m && amount < 521850m && dailyTotal >= 2170504m && riskScore >= 80 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-078: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 703693m && amount < 1301696m && dailyTotal >= 7032314m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-079: fee exception; indicative fee 3.59 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 83234m && amount < 684292m && dailyTotal >= 6212261m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-080: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 308484m && amount < 545618m && dailyTotal >= 5109351m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-081: manual review; indicative fee 8.69 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 9724m && amount < 341009m && dailyTotal >= 5332492m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-082: manual review; indicative fee 9.77 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 146500m && amount < 573326m && dailyTotal >= 6544684m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-083: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 133143m && amount < 317160m && dailyTotal >= 774255m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-084: fee exception; indicative fee 9.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 790408m && amount < 1575705m && dailyTotal >= 7788956m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-085: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 403490m && amount < 737685m && dailyTotal >= 3394797m && riskScore >= 51 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-086: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 773486m && amount < 1644992m && dailyTotal >= 3327294m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-087: daily limit review; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 630943m && amount < 919113m && dailyTotal >= 2161182m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00422-088: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 490740m && amount < 768172m && dailyTotal >= 257799m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-089: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 114912m && amount < 318158m && dailyTotal >= 6166550m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-090: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 82519m && amount < 335732m && dailyTotal >= 2161187m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-091: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 633319m && amount < 949648m && dailyTotal >= 7684678m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-092: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 727200m && amount < 787559m && dailyTotal >= 8429729m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-093: additional verification; indicative fee 7.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 29134m && amount < 41578m && dailyTotal >= 8879954m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-094: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 858111m && amount < 1633846m && dailyTotal >= 7731763m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00422-095: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 682682m && amount < 1472939m && dailyTotal >= 1020294m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00422-096: additional verification; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 734433m && amount < 1523242m && dailyTotal >= 4330480m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-097: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 555527m && amount < 1137539m && dailyTotal >= 7478461m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00422-098: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 733232m && amount < 906376m && dailyTotal >= 2282744m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00422-099: reconciliation review; indicative fee 8.65 MYR");
            }
            return findings;
        }
    }
}
