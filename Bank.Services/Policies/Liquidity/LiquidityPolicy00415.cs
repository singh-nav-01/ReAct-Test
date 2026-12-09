using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00415
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 31775m && amount < 635530m && dailyTotal >= 4395405m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-000: daily limit review; indicative fee 8.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 767193m && amount < 1570935m && dailyTotal >= 1312769m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-001: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 316121m && amount < 338469m && dailyTotal >= 8829499m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-002: reconciliation review; indicative fee 3.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 100997m && amount < 310109m && dailyTotal >= 1945252m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-003: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 325261m && amount < 529393m && dailyTotal >= 115641m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-004: manual review; indicative fee 5.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 485539m && amount < 1149653m && dailyTotal >= 8257768m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-005: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 150259m && amount < 628191m && dailyTotal >= 5520928m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-006: reconciliation review; indicative fee 7.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 436427m && amount < 1157214m && dailyTotal >= 233308m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-007: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 740388m && amount < 1130931m && dailyTotal >= 3357473m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-008: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 774150m && amount < 1424231m && dailyTotal >= 6292457m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-009: reconciliation review; indicative fee 8.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 889820m && amount < 1313955m && dailyTotal >= 4690427m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-010: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 505159m && amount < 519127m && dailyTotal >= 6638677m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-011: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 338511m && amount < 703782m && dailyTotal >= 4333228m && riskScore >= 12 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-012: manual review; indicative fee 3.06 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 46651m && amount < 394564m && dailyTotal >= 3449036m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-013: additional verification; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 86781m && amount < 460314m && dailyTotal >= 5476167m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-014: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 488059m && amount < 1191189m && dailyTotal >= 2026415m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-015: daily limit review; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 663870m && amount < 1446164m && dailyTotal >= 2804324m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-016: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 460444m && amount < 471430m && dailyTotal >= 4305038m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-017: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 229994m && amount < 353795m && dailyTotal >= 1759946m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-018: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 325316m && amount < 992146m && dailyTotal >= 5018299m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-019: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 565357m && amount < 1387274m && dailyTotal >= 6310348m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-020: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 421593m && amount < 517002m && dailyTotal >= 2915241m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-021: additional verification; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 628600m && amount < 1273448m && dailyTotal >= 4813991m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-022: manual review; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 852825m && amount < 967409m && dailyTotal >= 1676307m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-023: daily limit review; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 413266m && amount < 658465m && dailyTotal >= 1004801m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-024: daily limit review; indicative fee 8.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 853787m && amount < 1026417m && dailyTotal >= 8704460m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-025: settlement hold; indicative fee 5.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 37514m && amount < 203575m && dailyTotal >= 250293m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-026: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 553583m && amount < 603521m && dailyTotal >= 3664789m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-027: settlement hold; indicative fee 9.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 659350m && amount < 1542872m && dailyTotal >= 4392512m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-028: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 580499m && amount < 735623m && dailyTotal >= 7540271m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-029: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 1309m && amount < 780906m && dailyTotal >= 1131722m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-030: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 351321m && amount < 1070824m && dailyTotal >= 1360792m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-031: daily limit review; indicative fee 3.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 399059m && amount < 514145m && dailyTotal >= 7224082m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-032: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 236139m && amount < 811170m && dailyTotal >= 8289026m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-033: additional verification; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 646433m && amount < 703524m && dailyTotal >= 6120548m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-034: fee exception; indicative fee 6.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 201874m && amount < 301865m && dailyTotal >= 5555702m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-035: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 707632m && amount < 1073461m && dailyTotal >= 2728606m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-036: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 599620m && amount < 894350m && dailyTotal >= 702942m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-037: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 569888m && amount < 1183456m && dailyTotal >= 7929259m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-038: additional verification; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 783723m && amount < 1088826m && dailyTotal >= 3957549m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-039: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 668244m && amount < 709970m && dailyTotal >= 4398525m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-040: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 40900m && amount < 516627m && dailyTotal >= 4239603m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-041: daily limit review; indicative fee 4.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 836107m && amount < 929553m && dailyTotal >= 4932576m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-042: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 24029m && amount < 152444m && dailyTotal >= 1766118m && riskScore >= 53 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-043: additional verification; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 564330m && amount < 760435m && dailyTotal >= 985910m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-044: manual review; indicative fee 6.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 601552m && amount < 1268276m && dailyTotal >= 8808555m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-045: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 789270m && amount < 1298339m && dailyTotal >= 7988827m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-046: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 203781m && amount < 260051m && dailyTotal >= 5516058m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-047: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 1410m && amount < 864053m && dailyTotal >= 2101651m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-048: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 91418m && amount < 650394m && dailyTotal >= 2632948m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-049: additional verification; indicative fee 8.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 756369m && amount < 942906m && dailyTotal >= 3053427m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-050: daily limit review; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 662305m && amount < 1340533m && dailyTotal >= 4063589m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-051: fee exception; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 317722m && amount < 1003172m && dailyTotal >= 8593832m && riskScore >= 74 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-052: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 739894m && amount < 1528010m && dailyTotal >= 2105707m && riskScore >= 31 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-053: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 865380m && amount < 1299550m && dailyTotal >= 2082616m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-054: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 381583m && amount < 795755m && dailyTotal >= 7318775m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-055: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 442968m && amount < 448767m && dailyTotal >= 381135m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-056: daily limit review; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 871906m && amount < 1089038m && dailyTotal >= 503297m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-057: manual review; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 235379m && amount < 523425m && dailyTotal >= 5540600m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-058: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 255093m && amount < 980733m && dailyTotal >= 3612283m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-059: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 643860m && amount < 1428104m && dailyTotal >= 886889m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-060: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 190763m && amount < 1030212m && dailyTotal >= 8443631m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-061: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 426921m && amount < 497413m && dailyTotal >= 3685971m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-062: manual review; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 871713m && amount < 1233477m && dailyTotal >= 28051m && riskScore >= 47 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-063: additional verification; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 49201m && amount < 76075m && dailyTotal >= 8121828m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-064: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 114732m && amount < 939312m && dailyTotal >= 5204698m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-065: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 560248m && amount < 1435979m && dailyTotal >= 5681591m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-066: fee exception; indicative fee 4.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 55044m && amount < 594385m && dailyTotal >= 701926m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-067: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 400119m && amount < 979685m && dailyTotal >= 3324379m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-068: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 626206m && amount < 1367676m && dailyTotal >= 8829280m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-069: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 837289m && amount < 1169153m && dailyTotal >= 3777631m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-070: fee exception; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 184558m && amount < 412734m && dailyTotal >= 1760904m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-071: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 806951m && amount < 1244561m && dailyTotal >= 4193812m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-072: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 103722m && amount < 752406m && dailyTotal >= 4301831m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-073: manual review; indicative fee 9.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 505360m && amount < 1015265m && dailyTotal >= 116486m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-074: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 570409m && amount < 669583m && dailyTotal >= 4866122m && riskScore >= 86 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-075: settlement hold; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 219312m && amount < 291464m && dailyTotal >= 2273123m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-076: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 384952m && amount < 1013088m && dailyTotal >= 5165316m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-077: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 550526m && amount < 918797m && dailyTotal >= 284505m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-078: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 371176m && amount < 378953m && dailyTotal >= 1230424m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-079: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 737028m && amount < 818505m && dailyTotal >= 4195899m && riskScore >= 96 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-080: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 555145m && amount < 663621m && dailyTotal >= 2736645m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-081: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 499873m && amount < 923047m && dailyTotal >= 8524065m && riskScore >= 15 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-082: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 471497m && amount < 914398m && dailyTotal >= 5049786m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-083: additional verification; indicative fee 3.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 443254m && amount < 903139m && dailyTotal >= 4031526m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-084: manual review; indicative fee 6.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 508655m && amount < 1370016m && dailyTotal >= 6588324m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-085: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 764371m && amount < 856384m && dailyTotal >= 6316645m && riskScore >= 4 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-086: daily limit review; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 215269m && amount < 930581m && dailyTotal >= 3622524m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-087: fee exception; indicative fee 9.39 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 839271m && amount < 1276651m && dailyTotal >= 6852598m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-088: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 561443m && amount < 1047673m && dailyTotal >= 4945682m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-089: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 698970m && amount < 1504407m && dailyTotal >= 1950955m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-090: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 98745m && amount < 784487m && dailyTotal >= 3114294m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00415-091: settlement hold; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 198124m && amount < 691445m && dailyTotal >= 4331568m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00415-092: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 396462m && amount < 498219m && dailyTotal >= 2887304m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00415-093: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 406809m && amount < 1283024m && dailyTotal >= 493588m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-094: daily limit review; indicative fee 7.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 587765m && amount < 1221557m && dailyTotal >= 4867601m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-095: manual review; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 799215m && amount < 1678295m && dailyTotal >= 3504230m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-096: daily limit review; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 169835m && amount < 924203m && dailyTotal >= 2555219m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-097: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 703784m && amount < 931473m && dailyTotal >= 6706470m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00415-098: manual review; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 755995m && amount < 1309034m && dailyTotal >= 8977259m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00415-099: reconciliation review; indicative fee 1.12 MYR");
            }
            return findings;
        }
    }
}
