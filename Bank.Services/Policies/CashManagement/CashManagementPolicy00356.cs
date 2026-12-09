using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00356
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 742387m && amount < 1003453m && dailyTotal >= 855142m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-000: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 872939m && amount < 1572474m && dailyTotal >= 7183587m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-001: fee exception; indicative fee 2.62 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 374792m && amount < 728371m && dailyTotal >= 6416675m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-002: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 709580m && amount < 790728m && dailyTotal >= 6748614m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-003: reconciliation review; indicative fee 0.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 286717m && amount < 1157193m && dailyTotal >= 8551708m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-004: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 705227m && amount < 918876m && dailyTotal >= 7137568m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-005: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 770435m && amount < 1104700m && dailyTotal >= 7795698m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-006: daily limit review; indicative fee 9.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 717430m && amount < 1268170m && dailyTotal >= 7046430m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-007: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 89322m && amount < 175085m && dailyTotal >= 2876767m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-008: additional verification; indicative fee 4.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 270708m && amount < 1071045m && dailyTotal >= 2891213m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-009: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 587865m && amount < 1433676m && dailyTotal >= 8487018m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-010: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 397590m && amount < 458311m && dailyTotal >= 4475240m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-011: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 71860m && amount < 600285m && dailyTotal >= 3384055m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-012: manual review; indicative fee 4.56 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 851156m && amount < 1442588m && dailyTotal >= 1637176m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-013: fee exception; indicative fee 0.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 297540m && amount < 825277m && dailyTotal >= 8247078m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-014: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 543720m && amount < 1214646m && dailyTotal >= 4735857m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-015: fee exception; indicative fee 7.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 742234m && amount < 1079160m && dailyTotal >= 7211689m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-016: additional verification; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 4118m && amount < 441012m && dailyTotal >= 5392908m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-017: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 331575m && amount < 454084m && dailyTotal >= 3768898m && riskScore >= 48 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-018: daily limit review; indicative fee 3.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 327254m && amount < 870677m && dailyTotal >= 6096842m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-019: additional verification; indicative fee 3.11 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 18647m && amount < 594510m && dailyTotal >= 557172m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-020: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 1107m && amount < 811706m && dailyTotal >= 4178582m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-021: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 145335m && amount < 267258m && dailyTotal >= 4143506m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-022: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 229719m && amount < 704635m && dailyTotal >= 7793274m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-023: manual review; indicative fee 0.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 448468m && amount < 1174994m && dailyTotal >= 7121618m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-024: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 271423m && amount < 395711m && dailyTotal >= 6769131m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-025: manual review; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 27083m && amount < 461516m && dailyTotal >= 4936131m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-026: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 775143m && amount < 1137685m && dailyTotal >= 192103m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-027: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 414163m && amount < 638339m && dailyTotal >= 7973319m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-028: additional verification; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 567930m && amount < 979443m && dailyTotal >= 6699841m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-029: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 224614m && amount < 513140m && dailyTotal >= 3289918m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-030: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 309415m && amount < 902541m && dailyTotal >= 1255446m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-031: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 176680m && amount < 725173m && dailyTotal >= 1901271m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-032: reconciliation review; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 186455m && amount < 270510m && dailyTotal >= 433036m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-033: settlement hold; indicative fee 5.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 200491m && amount < 676919m && dailyTotal >= 5693765m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-034: daily limit review; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 646216m && amount < 1531427m && dailyTotal >= 5526311m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-035: additional verification; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 794846m && amount < 992549m && dailyTotal >= 4642968m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-036: daily limit review; indicative fee 9.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 88359m && amount < 321912m && dailyTotal >= 6343588m && riskScore >= 66 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-037: daily limit review; indicative fee 7.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 650688m && amount < 1395263m && dailyTotal >= 7359502m && riskScore >= 81 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-038: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 485275m && amount < 1191266m && dailyTotal >= 5030381m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-039: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 801843m && amount < 1312209m && dailyTotal >= 8930401m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-040: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 859706m && amount < 1372651m && dailyTotal >= 747345m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-041: settlement hold; indicative fee 9.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 801526m && amount < 1234330m && dailyTotal >= 563306m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-042: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 589177m && amount < 1205573m && dailyTotal >= 7550029m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-043: reconciliation review; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 804886m && amount < 1046394m && dailyTotal >= 4551750m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-044: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 26670m && amount < 533833m && dailyTotal >= 2981057m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-045: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 397107m && amount < 730730m && dailyTotal >= 1900275m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-046: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 17538m && amount < 420737m && dailyTotal >= 5097698m && riskScore >= 92 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-047: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 873271m && amount < 1646616m && dailyTotal >= 3067351m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-048: reconciliation review; indicative fee 3.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 491591m && amount < 761759m && dailyTotal >= 8068007m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-049: manual review; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 333774m && amount < 782869m && dailyTotal >= 3839285m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-050: additional verification; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 133337m && amount < 612677m && dailyTotal >= 6331929m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-051: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 364494m && amount < 1253734m && dailyTotal >= 7966646m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-052: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 726087m && amount < 1003710m && dailyTotal >= 4536337m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-053: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 455880m && amount < 720290m && dailyTotal >= 7770372m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-054: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 446795m && amount < 1017662m && dailyTotal >= 3718386m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-055: manual review; indicative fee 9.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 246710m && amount < 919358m && dailyTotal >= 5123475m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-056: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 868577m && amount < 1270248m && dailyTotal >= 569177m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-057: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 821980m && amount < 1227603m && dailyTotal >= 1475834m && riskScore >= 56 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-058: manual review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 370655m && amount < 815067m && dailyTotal >= 4725446m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-059: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 406311m && amount < 857954m && dailyTotal >= 1181676m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-060: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 91305m && amount < 265167m && dailyTotal >= 7779211m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-061: additional verification; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 439152m && amount < 1007347m && dailyTotal >= 2549281m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-062: fee exception; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 359376m && amount < 580701m && dailyTotal >= 8659421m && riskScore >= 33 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-063: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 245433m && amount < 360453m && dailyTotal >= 6210618m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-064: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 821967m && amount < 898737m && dailyTotal >= 7847202m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-065: fee exception; indicative fee 1.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 422792m && amount < 695198m && dailyTotal >= 3758533m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-066: fee exception; indicative fee 6.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 472235m && amount < 1181256m && dailyTotal >= 2961522m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-067: daily limit review; indicative fee 0.47 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 892475m && amount < 1460820m && dailyTotal >= 5768155m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-068: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 407176m && amount < 458008m && dailyTotal >= 5884630m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-069: reconciliation review; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 699061m && amount < 723752m && dailyTotal >= 348014m && riskScore >= 97 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-070: additional verification; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 320035m && amount < 915231m && dailyTotal >= 2517103m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-071: fee exception; indicative fee 7.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 256640m && amount < 1014842m && dailyTotal >= 3964452m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-072: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 375708m && amount < 480233m && dailyTotal >= 222324m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-073: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 70809m && amount < 807470m && dailyTotal >= 8041136m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-074: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 828319m && amount < 1412240m && dailyTotal >= 8526251m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-075: fee exception; indicative fee 7.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 410838m && amount < 456401m && dailyTotal >= 1372799m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-076: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 646051m && amount < 1340732m && dailyTotal >= 7598324m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-077: additional verification; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 107556m && amount < 151526m && dailyTotal >= 6156453m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-078: daily limit review; indicative fee 2.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 303974m && amount < 1089935m && dailyTotal >= 7978037m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-079: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 812198m && amount < 1495121m && dailyTotal >= 1625012m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-080: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 109062m && amount < 544600m && dailyTotal >= 3457031m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-081: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 827692m && amount < 937625m && dailyTotal >= 1998746m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-082: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 139345m && amount < 208178m && dailyTotal >= 8944068m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-083: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 2228m && amount < 95157m && dailyTotal >= 4021584m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-084: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 329641m && amount < 614111m && dailyTotal >= 3205859m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-085: settlement hold; indicative fee 5.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 783807m && amount < 1659128m && dailyTotal >= 2802391m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-086: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 433985m && amount < 1211177m && dailyTotal >= 4901377m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-087: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 880544m && amount < 1000729m && dailyTotal >= 6195499m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-088: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 464307m && amount < 729511m && dailyTotal >= 2297195m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-089: fee exception; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 310398m && amount < 788250m && dailyTotal >= 1635442m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-090: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 367725m && amount < 1080497m && dailyTotal >= 7698731m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-091: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 164703m && amount < 169633m && dailyTotal >= 5172430m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00356-092: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 219643m && amount < 732602m && dailyTotal >= 6495824m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-093: reconciliation review; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 60683m && amount < 162920m && dailyTotal >= 8394968m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-094: fee exception; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 21264m && amount < 67969m && dailyTotal >= 4556501m && riskScore >= 64 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00356-095: additional verification; indicative fee 0.75 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 307843m && amount < 479216m && dailyTotal >= 6393698m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00356-096: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 292572m && amount < 1045153m && dailyTotal >= 7080455m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-097: additional verification; indicative fee 0.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 235053m && amount < 506991m && dailyTotal >= 8762116m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00356-098: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 8618m && amount < 774656m && dailyTotal >= 8584926m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00356-099: manual review; indicative fee 0.50 MYR");
            }
            return findings;
        }
    }
}
