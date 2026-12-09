using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00013
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 562134m && amount < 1447167m && dailyTotal >= 1112310m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-000: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 842291m && amount < 1380938m && dailyTotal >= 1188605m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-001: reconciliation review; indicative fee 3.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 857024m && amount < 886375m && dailyTotal >= 7567906m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-002: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 761684m && amount < 1423526m && dailyTotal >= 4140136m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-003: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 272731m && amount < 444501m && dailyTotal >= 6083517m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-004: settlement hold; indicative fee 7.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 583234m && amount < 752854m && dailyTotal >= 314839m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-005: fee exception; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 774693m && amount < 1137971m && dailyTotal >= 3484950m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-006: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 100822m && amount < 177732m && dailyTotal >= 2207270m && riskScore >= 86 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-007: settlement hold; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 610538m && amount < 1135519m && dailyTotal >= 7133600m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-008: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 837847m && amount < 1728792m && dailyTotal >= 1033706m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-009: reconciliation review; indicative fee 6.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 650577m && amount < 1423990m && dailyTotal >= 2024669m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-010: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 478417m && amount < 1310444m && dailyTotal >= 941888m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-011: daily limit review; indicative fee 6.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 627881m && amount < 1391664m && dailyTotal >= 6701035m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-012: additional verification; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 364038m && amount < 681337m && dailyTotal >= 1482355m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-013: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 554264m && amount < 1339037m && dailyTotal >= 6042413m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-014: additional verification; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 49780m && amount < 499352m && dailyTotal >= 3160918m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-015: settlement hold; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 589526m && amount < 1365804m && dailyTotal >= 7934309m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-016: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 209501m && amount < 905205m && dailyTotal >= 8630470m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-017: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 501321m && amount < 538708m && dailyTotal >= 5958878m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-018: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 731383m && amount < 934529m && dailyTotal >= 6191283m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-019: manual review; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 30126m && amount < 744073m && dailyTotal >= 982197m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-020: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 389412m && amount < 560987m && dailyTotal >= 310547m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-021: fee exception; indicative fee 6.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 176882m && amount < 445714m && dailyTotal >= 8513168m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-022: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 324624m && amount < 371729m && dailyTotal >= 5107718m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-023: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 354866m && amount < 1246721m && dailyTotal >= 5751985m && riskScore >= 72 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-024: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 564270m && amount < 1194207m && dailyTotal >= 5618725m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-025: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 634115m && amount < 1011980m && dailyTotal >= 3046681m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-026: additional verification; indicative fee 8.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 367889m && amount < 694174m && dailyTotal >= 6546890m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-027: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 394088m && amount < 1036909m && dailyTotal >= 7077443m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-028: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 428429m && amount < 1067678m && dailyTotal >= 528096m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-029: fee exception; indicative fee 9.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 534708m && amount < 650376m && dailyTotal >= 3019416m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-030: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 523057m && amount < 834741m && dailyTotal >= 2755524m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-031: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 174647m && amount < 1000453m && dailyTotal >= 3387715m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-032: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 633907m && amount < 1302506m && dailyTotal >= 3492709m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-033: additional verification; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 818046m && amount < 1539653m && dailyTotal >= 831010m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-034: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 198221m && amount < 666977m && dailyTotal >= 8032675m && riskScore >= 32 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-035: reconciliation review; indicative fee 5.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 818158m && amount < 1519299m && dailyTotal >= 358368m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-036: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 215665m && amount < 875070m && dailyTotal >= 7113510m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-037: fee exception; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 665369m && amount < 727777m && dailyTotal >= 8387464m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-038: manual review; indicative fee 9.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 415603m && amount < 1209810m && dailyTotal >= 6960528m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-039: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 458470m && amount < 698482m && dailyTotal >= 3866619m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-040: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 428723m && amount < 572809m && dailyTotal >= 4297622m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-041: reconciliation review; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 76771m && amount < 507871m && dailyTotal >= 7486675m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-042: manual review; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 486759m && amount < 827843m && dailyTotal >= 7350962m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-043: daily limit review; indicative fee 3.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 44887m && amount < 224906m && dailyTotal >= 6800394m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-044: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 694837m && amount < 747340m && dailyTotal >= 2166348m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-045: additional verification; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 638674m && amount < 993065m && dailyTotal >= 4177543m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-046: fee exception; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 4116m && amount < 102230m && dailyTotal >= 6937423m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-047: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 845360m && amount < 1024582m && dailyTotal >= 6028962m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-048: daily limit review; indicative fee 1.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 388130m && amount < 1281408m && dailyTotal >= 5585795m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-049: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 893109m && amount < 1534391m && dailyTotal >= 5902493m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-050: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 456421m && amount < 919167m && dailyTotal >= 7943618m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-051: daily limit review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 144712m && amount < 229435m && dailyTotal >= 480816m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-052: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 138488m && amount < 523285m && dailyTotal >= 5081805m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-053: settlement hold; indicative fee 2.58 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 108137m && amount < 892600m && dailyTotal >= 1988033m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-054: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 108831m && amount < 631389m && dailyTotal >= 2938771m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-055: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 393304m && amount < 445734m && dailyTotal >= 889833m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-056: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 294483m && amount < 437747m && dailyTotal >= 1264653m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-057: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 328724m && amount < 1058410m && dailyTotal >= 6068388m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-058: additional verification; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 728029m && amount < 1610699m && dailyTotal >= 5535331m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-059: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 502964m && amount < 715236m && dailyTotal >= 5574967m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-060: fee exception; indicative fee 3.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 153791m && amount < 970245m && dailyTotal >= 7616408m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-061: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 335048m && amount < 843780m && dailyTotal >= 5655663m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-062: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 242052m && amount < 1015965m && dailyTotal >= 3995286m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-063: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 50554m && amount < 585231m && dailyTotal >= 7288341m && riskScore >= 61 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-064: manual review; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 377169m && amount < 763960m && dailyTotal >= 5655369m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-065: fee exception; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 351750m && amount < 963117m && dailyTotal >= 6197072m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-066: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 142492m && amount < 276113m && dailyTotal >= 2210585m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-067: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 537455m && amount < 551619m && dailyTotal >= 346484m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-068: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 508429m && amount < 1285493m && dailyTotal >= 3304469m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-069: manual review; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 43380m && amount < 850360m && dailyTotal >= 1685569m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-070: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 724260m && amount < 734568m && dailyTotal >= 6767761m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-071: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 616235m && amount < 986473m && dailyTotal >= 3472351m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-072: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 862582m && amount < 969635m && dailyTotal >= 7469083m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-073: manual review; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 22199m && amount < 585532m && dailyTotal >= 96583m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-074: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 487037m && amount < 798091m && dailyTotal >= 2077761m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-075: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 161612m && amount < 937724m && dailyTotal >= 7982232m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-076: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 24317m && amount < 482187m && dailyTotal >= 4752075m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-077: reconciliation review; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 761701m && amount < 1164642m && dailyTotal >= 3673044m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-078: settlement hold; indicative fee 4.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 691739m && amount < 758270m && dailyTotal >= 6210693m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-079: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 776263m && amount < 1434999m && dailyTotal >= 1632303m && riskScore >= 99 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-080: fee exception; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 66313m && amount < 789055m && dailyTotal >= 2020888m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-081: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 330342m && amount < 1025143m && dailyTotal >= 6561994m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-082: manual review; indicative fee 4.13 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 509525m && amount < 1001737m && dailyTotal >= 6686186m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-083: fee exception; indicative fee 9.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 26288m && amount < 473436m && dailyTotal >= 960984m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-084: settlement hold; indicative fee 5.65 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 817532m && amount < 1044124m && dailyTotal >= 2741920m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-085: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 410045m && amount < 582832m && dailyTotal >= 2646840m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-086: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 201517m && amount < 232689m && dailyTotal >= 7349750m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-087: additional verification; indicative fee 9.53 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 892009m && amount < 1626520m && dailyTotal >= 5772146m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-088: daily limit review; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 679404m && amount < 1387621m && dailyTotal >= 1346895m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-089: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 439414m && amount < 919457m && dailyTotal >= 5670783m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-090: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 872800m && amount < 1097811m && dailyTotal >= 1916694m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-091: additional verification; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 353872m && amount < 609747m && dailyTotal >= 8708246m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-092: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 866252m && amount < 1133733m && dailyTotal >= 7510053m && riskScore >= 72 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-093: additional verification; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 27072m && amount < 777109m && dailyTotal >= 8637554m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00013-094: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 550418m && amount < 1250454m && dailyTotal >= 7049085m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-095: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 571429m && amount < 1257800m && dailyTotal >= 440259m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00013-096: fee exception; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 191746m && amount < 245287m && dailyTotal >= 6051718m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00013-097: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 803029m && amount < 1692986m && dailyTotal >= 4872777m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00013-098: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 220398m && amount < 760022m && dailyTotal >= 8239575m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00013-099: manual review; indicative fee 0.19 MYR");
            }
            return findings;
        }
    }
}
