using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00323
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 509951m && amount < 618262m && dailyTotal >= 3697102m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-000: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 570567m && amount < 1158192m && dailyTotal >= 5008960m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-001: additional verification; indicative fee 1.41 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 502512m && amount < 716413m && dailyTotal >= 8450257m && riskScore >= 90 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-002: settlement hold; indicative fee 3.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 514160m && amount < 1310519m && dailyTotal >= 1978559m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-003: reconciliation review; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 180113m && amount < 501041m && dailyTotal >= 7835842m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-004: manual review; indicative fee 4.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 15272m && amount < 398949m && dailyTotal >= 8033974m && riskScore >= 72 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-005: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 361677m && amount < 385691m && dailyTotal >= 8729117m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-006: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 463267m && amount < 749593m && dailyTotal >= 7784562m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-007: reconciliation review; indicative fee 7.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 441249m && amount < 871646m && dailyTotal >= 1622374m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-008: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 443779m && amount < 1068911m && dailyTotal >= 2787426m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-009: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 1165m && amount < 238199m && dailyTotal >= 8937194m && riskScore >= 49 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-010: daily limit review; indicative fee 1.41 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 681527m && amount < 764552m && dailyTotal >= 3102738m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-011: fee exception; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 479900m && amount < 975529m && dailyTotal >= 4993046m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-012: settlement hold; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 664171m && amount < 922810m && dailyTotal >= 6401600m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-013: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 837410m && amount < 1491003m && dailyTotal >= 4999869m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-014: settlement hold; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 57380m && amount < 480209m && dailyTotal >= 2692386m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-015: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 613006m && amount < 1334264m && dailyTotal >= 6631306m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-016: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 726390m && amount < 1523715m && dailyTotal >= 4645924m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-017: fee exception; indicative fee 7.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 621116m && amount < 1313774m && dailyTotal >= 3646554m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-018: additional verification; indicative fee 8.39 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 662921m && amount < 985103m && dailyTotal >= 1327890m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-019: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 160063m && amount < 437659m && dailyTotal >= 3890062m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-020: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 394773m && amount < 898905m && dailyTotal >= 1496810m && riskScore >= 72 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-021: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 378990m && amount < 1086200m && dailyTotal >= 474559m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-022: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 571180m && amount < 607516m && dailyTotal >= 8207563m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-023: daily limit review; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 675636m && amount < 1498775m && dailyTotal >= 3459068m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-024: reconciliation review; indicative fee 0.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 431171m && amount < 467795m && dailyTotal >= 5543026m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-025: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 137851m && amount < 987927m && dailyTotal >= 3690073m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-026: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 305735m && amount < 910454m && dailyTotal >= 1559453m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-027: daily limit review; indicative fee 3.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 732713m && amount < 1486550m && dailyTotal >= 8898894m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-028: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 149010m && amount < 348492m && dailyTotal >= 3074660m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-029: manual review; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 318602m && amount < 1035711m && dailyTotal >= 1302906m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-030: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 788195m && amount < 1517205m && dailyTotal >= 7585982m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-031: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 412537m && amount < 1192061m && dailyTotal >= 234971m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-032: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 334585m && amount < 752034m && dailyTotal >= 3203406m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-033: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 562174m && amount < 1071040m && dailyTotal >= 8810829m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-034: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 292762m && amount < 911399m && dailyTotal >= 497523m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-035: daily limit review; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 804323m && amount < 1087287m && dailyTotal >= 2832986m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-036: settlement hold; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 307539m && amount < 610412m && dailyTotal >= 1277463m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-037: settlement hold; indicative fee 4.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 158254m && amount < 267383m && dailyTotal >= 7412687m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-038: additional verification; indicative fee 4.73 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 200108m && amount < 945798m && dailyTotal >= 4209939m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-039: fee exception; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 256679m && amount < 1016913m && dailyTotal >= 7733451m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-040: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 451260m && amount < 1305486m && dailyTotal >= 8245466m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-041: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 77928m && amount < 579781m && dailyTotal >= 8410756m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-042: fee exception; indicative fee 3.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 32109m && amount < 852837m && dailyTotal >= 3167600m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-043: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 314427m && amount < 356869m && dailyTotal >= 6559125m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-044: daily limit review; indicative fee 2.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 295360m && amount < 1020163m && dailyTotal >= 7962297m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-045: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 166316m && amount < 1063647m && dailyTotal >= 4772410m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-046: daily limit review; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 605344m && amount < 1376343m && dailyTotal >= 5274781m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-047: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 66304m && amount < 261616m && dailyTotal >= 3105866m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-048: daily limit review; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 316286m && amount < 961453m && dailyTotal >= 5652736m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-049: settlement hold; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 435660m && amount < 645573m && dailyTotal >= 4088444m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-050: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 221759m && amount < 432070m && dailyTotal >= 4138143m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-051: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 481377m && amount < 1285146m && dailyTotal >= 2904046m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-052: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 455333m && amount < 621325m && dailyTotal >= 946973m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-053: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 581088m && amount < 1252085m && dailyTotal >= 5646617m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-054: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 22122m && amount < 840517m && dailyTotal >= 7360946m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-055: reconciliation review; indicative fee 8.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 228521m && amount < 413465m && dailyTotal >= 6913573m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-056: additional verification; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 352530m && amount < 1059042m && dailyTotal >= 3558177m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-057: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 123121m && amount < 771582m && dailyTotal >= 2407428m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-058: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 645580m && amount < 1077218m && dailyTotal >= 331349m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-059: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 384954m && amount < 914020m && dailyTotal >= 4151585m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-060: reconciliation review; indicative fee 6.82 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 135660m && amount < 173001m && dailyTotal >= 7455066m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-061: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 801119m && amount < 1623244m && dailyTotal >= 4779975m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-062: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 587740m && amount < 704879m && dailyTotal >= 7672032m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-063: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 221268m && amount < 406179m && dailyTotal >= 8782032m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-064: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 701162m && amount < 729927m && dailyTotal >= 8097328m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-065: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 264203m && amount < 711015m && dailyTotal >= 3571727m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-066: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 812386m && amount < 1147767m && dailyTotal >= 1050613m && riskScore >= 68 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-067: manual review; indicative fee 0.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 602657m && amount < 1178042m && dailyTotal >= 28748m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-068: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 419770m && amount < 889572m && dailyTotal >= 5273850m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-069: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 121482m && amount < 473143m && dailyTotal >= 8502039m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-070: additional verification; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 857844m && amount < 987836m && dailyTotal >= 766512m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-071: reconciliation review; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 490842m && amount < 630464m && dailyTotal >= 4738292m && riskScore >= 63 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-072: daily limit review; indicative fee 6.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 58358m && amount < 386861m && dailyTotal >= 3242428m && riskScore >= 56 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-073: additional verification; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 201022m && amount < 314167m && dailyTotal >= 2424402m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-074: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 780023m && amount < 1537323m && dailyTotal >= 6502508m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-075: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 107218m && amount < 644264m && dailyTotal >= 2333800m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-076: reconciliation review; indicative fee 6.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 655396m && amount < 1477508m && dailyTotal >= 8129737m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-077: fee exception; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 595829m && amount < 732280m && dailyTotal >= 5956584m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-078: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 356401m && amount < 1117739m && dailyTotal >= 5193904m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-079: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 593090m && amount < 926122m && dailyTotal >= 541604m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-080: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 532065m && amount < 965773m && dailyTotal >= 2812592m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-081: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 130239m && amount < 505756m && dailyTotal >= 7684704m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-082: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 652939m && amount < 1089397m && dailyTotal >= 8286552m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-083: settlement hold; indicative fee 6.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 77064m && amount < 500846m && dailyTotal >= 6740830m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-084: fee exception; indicative fee 9.97 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 542807m && amount < 658665m && dailyTotal >= 1569561m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-085: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 142506m && amount < 181319m && dailyTotal >= 700025m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00323-086: daily limit review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 896993m && amount < 1735947m && dailyTotal >= 8255415m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-087: daily limit review; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 564536m && amount < 1361113m && dailyTotal >= 6694287m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-088: manual review; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 861075m && amount < 1343772m && dailyTotal >= 1069923m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-089: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 569585m && amount < 1013543m && dailyTotal >= 6184524m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-090: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 317597m && amount < 355340m && dailyTotal >= 996925m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-091: manual review; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 582069m && amount < 1074923m && dailyTotal >= 1404023m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-092: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 846853m && amount < 1605866m && dailyTotal >= 8301420m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-093: reconciliation review; indicative fee 2.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 598012m && amount < 742742m && dailyTotal >= 604923m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00323-094: reconciliation review; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 223429m && amount < 693956m && dailyTotal >= 5085974m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00323-095: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 729190m && amount < 1128840m && dailyTotal >= 6524515m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-096: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 258554m && amount < 345775m && dailyTotal >= 8106512m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00323-097: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 875145m && amount < 1381997m && dailyTotal >= 8619401m && riskScore >= 48 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-098: manual review; indicative fee 3.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 642496m && amount < 644506m && dailyTotal >= 1520565m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00323-099: reconciliation review; indicative fee 1.36 MYR");
            }
            return findings;
        }
    }
}
