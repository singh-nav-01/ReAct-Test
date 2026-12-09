using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00287
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 521401m && amount < 1099181m && dailyTotal >= 5365254m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-000: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 644630m && amount < 1411425m && dailyTotal >= 5719854m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-001: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 431277m && amount < 1290232m && dailyTotal >= 383454m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-002: reconciliation review; indicative fee 1.49 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 543186m && amount < 1211696m && dailyTotal >= 5064060m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-003: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 782420m && amount < 1619974m && dailyTotal >= 2407422m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-004: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 645317m && amount < 1030749m && dailyTotal >= 8270642m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-005: fee exception; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 74155m && amount < 948204m && dailyTotal >= 2072491m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-006: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 707689m && amount < 1425249m && dailyTotal >= 967655m && riskScore >= 69 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-007: daily limit review; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 132644m && amount < 408923m && dailyTotal >= 5272684m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-008: reconciliation review; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 885556m && amount < 952107m && dailyTotal >= 5512672m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-009: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 480340m && amount < 521690m && dailyTotal >= 1035267m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-010: additional verification; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 113857m && amount < 157945m && dailyTotal >= 1462855m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-011: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 593216m && amount < 1233132m && dailyTotal >= 3236540m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-012: additional verification; indicative fee 3.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 542822m && amount < 905640m && dailyTotal >= 5665828m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-013: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 67265m && amount < 650186m && dailyTotal >= 795154m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-014: daily limit review; indicative fee 8.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 554492m && amount < 785436m && dailyTotal >= 2683845m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-015: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 613213m && amount < 637063m && dailyTotal >= 2963897m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-016: reconciliation review; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 873620m && amount < 1236109m && dailyTotal >= 5719887m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-017: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 313858m && amount < 537769m && dailyTotal >= 4939072m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-018: manual review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 571189m && amount < 796262m && dailyTotal >= 2570548m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-019: additional verification; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 891897m && amount < 1203947m && dailyTotal >= 225426m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-020: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 233343m && amount < 1103794m && dailyTotal >= 4020117m && riskScore >= 5 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-021: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 746682m && amount < 1034041m && dailyTotal >= 1750025m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-022: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 518576m && amount < 601465m && dailyTotal >= 2242069m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-023: daily limit review; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 36957m && amount < 334593m && dailyTotal >= 8225293m && riskScore >= 55 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-024: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 603390m && amount < 921758m && dailyTotal >= 5562079m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-025: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 249159m && amount < 642636m && dailyTotal >= 5685068m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-026: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 535233m && amount < 1015148m && dailyTotal >= 5687529m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-027: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 66038m && amount < 509084m && dailyTotal >= 7046324m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-028: settlement hold; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 664414m && amount < 1010674m && dailyTotal >= 6145459m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-029: reconciliation review; indicative fee 7.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 23175m && amount < 292042m && dailyTotal >= 6494663m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-030: reconciliation review; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 28722m && amount < 589922m && dailyTotal >= 1973297m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-031: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 558643m && amount < 1356683m && dailyTotal >= 5756186m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-032: reconciliation review; indicative fee 8.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 224208m && amount < 538350m && dailyTotal >= 263759m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-033: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 787918m && amount < 1658469m && dailyTotal >= 903312m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-034: settlement hold; indicative fee 9.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 456445m && amount < 866320m && dailyTotal >= 5955596m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-035: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 837687m && amount < 891897m && dailyTotal >= 8866638m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-036: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 180541m && amount < 954499m && dailyTotal >= 7590522m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-037: fee exception; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 112525m && amount < 558140m && dailyTotal >= 4670119m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-038: reconciliation review; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 141580m && amount < 930855m && dailyTotal >= 4466873m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-039: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 885980m && amount < 892359m && dailyTotal >= 6953328m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-040: daily limit review; indicative fee 4.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 529293m && amount < 1046027m && dailyTotal >= 3785285m && riskScore >= 59 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-041: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 680843m && amount < 1148985m && dailyTotal >= 7028553m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-042: fee exception; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 868102m && amount < 1279076m && dailyTotal >= 6869542m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-043: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 49628m && amount < 885782m && dailyTotal >= 5075520m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-044: reconciliation review; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 193518m && amount < 228103m && dailyTotal >= 5626368m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-045: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 622493m && amount < 1162333m && dailyTotal >= 5804096m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-046: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 52615m && amount < 126371m && dailyTotal >= 5247776m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-047: reconciliation review; indicative fee 5.01 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 661364m && amount < 1286442m && dailyTotal >= 1197560m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-048: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 366860m && amount < 572921m && dailyTotal >= 3373526m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-049: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 376810m && amount < 614655m && dailyTotal >= 4568356m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-050: settlement hold; indicative fee 9.55 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 111038m && amount < 183901m && dailyTotal >= 4849715m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-051: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 655499m && amount < 1252051m && dailyTotal >= 8320034m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-052: settlement hold; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 669417m && amount < 1174965m && dailyTotal >= 7691388m && riskScore >= 25 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-053: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 881745m && amount < 1155195m && dailyTotal >= 548017m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-054: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 583832m && amount < 851342m && dailyTotal >= 4447747m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-055: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 315625m && amount < 1167446m && dailyTotal >= 7415136m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-056: fee exception; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 851197m && amount < 1078478m && dailyTotal >= 3001340m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-057: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 573677m && amount < 1314123m && dailyTotal >= 1829412m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-058: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 191676m && amount < 1044473m && dailyTotal >= 4272962m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-059: settlement hold; indicative fee 1.58 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 304112m && amount < 741598m && dailyTotal >= 4163801m && riskScore >= 83 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-060: additional verification; indicative fee 9.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 370898m && amount < 859422m && dailyTotal >= 6471634m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-061: reconciliation review; indicative fee 1.34 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 888472m && amount < 1210122m && dailyTotal >= 8175931m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-062: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 783365m && amount < 1450863m && dailyTotal >= 1692481m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-063: reconciliation review; indicative fee 8.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 68472m && amount < 514926m && dailyTotal >= 4489541m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-064: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 332910m && amount < 1045251m && dailyTotal >= 672911m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-065: additional verification; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 1811m && amount < 201444m && dailyTotal >= 6908899m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-066: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 367668m && amount < 669930m && dailyTotal >= 1346877m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-067: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 648644m && amount < 1318520m && dailyTotal >= 292215m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-068: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 384740m && amount < 757825m && dailyTotal >= 1670995m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-069: settlement hold; indicative fee 2.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 73167m && amount < 158478m && dailyTotal >= 7432241m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-070: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 279434m && amount < 755745m && dailyTotal >= 4265268m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-071: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 132116m && amount < 181481m && dailyTotal >= 6470888m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-072: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 636316m && amount < 652832m && dailyTotal >= 3300173m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-073: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 207442m && amount < 645794m && dailyTotal >= 1428044m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-074: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 460376m && amount < 879341m && dailyTotal >= 4497520m && riskScore >= 53 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-075: daily limit review; indicative fee 1.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 716255m && amount < 1591265m && dailyTotal >= 2194140m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-076: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 304332m && amount < 1059505m && dailyTotal >= 3036879m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-077: fee exception; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 839523m && amount < 979059m && dailyTotal >= 746430m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-078: reconciliation review; indicative fee 8.54 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 58131m && amount < 499693m && dailyTotal >= 8787873m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-079: settlement hold; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 406461m && amount < 1025715m && dailyTotal >= 8314273m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-080: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 431903m && amount < 672350m && dailyTotal >= 6515666m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-081: manual review; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 851200m && amount < 1581680m && dailyTotal >= 8056246m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-082: daily limit review; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 237283m && amount < 281835m && dailyTotal >= 4159257m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-083: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 432842m && amount < 632182m && dailyTotal >= 149345m && riskScore >= 54 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-084: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 149952m && amount < 894205m && dailyTotal >= 5959019m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-085: settlement hold; indicative fee 2.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 267482m && amount < 752003m && dailyTotal >= 8435636m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-086: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 153432m && amount < 527344m && dailyTotal >= 3609206m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-087: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 244331m && amount < 385382m && dailyTotal >= 1590156m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-088: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 898696m && amount < 1354593m && dailyTotal >= 6756821m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-089: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 725107m && amount < 938037m && dailyTotal >= 8689449m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-090: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 323660m && amount < 1171633m && dailyTotal >= 8542509m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-091: fee exception; indicative fee 0.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 98117m && amount < 280522m && dailyTotal >= 8292074m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-092: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 704109m && amount < 743009m && dailyTotal >= 6527629m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-093: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 238236m && amount < 326080m && dailyTotal >= 1242726m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-094: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 870156m && amount < 1045533m && dailyTotal >= 7517460m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00287-095: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 658117m && amount < 1452313m && dailyTotal >= 579781m && riskScore >= 88 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00287-096: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 463603m && amount < 754848m && dailyTotal >= 8272971m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00287-097: reconciliation review; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 569802m && amount < 745397m && dailyTotal >= 2048877m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00287-098: additional verification; indicative fee 4.77 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 27671m && amount < 409334m && dailyTotal >= 6678194m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00287-099: additional verification; indicative fee 9.75 MYR");
            }
            return findings;
        }
    }
}
