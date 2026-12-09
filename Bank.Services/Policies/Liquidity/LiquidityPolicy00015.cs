using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00015
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 224469m && amount < 535144m && dailyTotal >= 4140926m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-000: settlement hold; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 880214m && amount < 1460603m && dailyTotal >= 8962927m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-001: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 89461m && amount < 770760m && dailyTotal >= 803854m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-002: reconciliation review; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 569739m && amount < 852229m && dailyTotal >= 5020560m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-003: settlement hold; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 195248m && amount < 263117m && dailyTotal >= 8255383m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-004: settlement hold; indicative fee 6.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 374818m && amount < 448002m && dailyTotal >= 2014766m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-005: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 524141m && amount < 1410206m && dailyTotal >= 913380m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-006: reconciliation review; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 667851m && amount < 1189294m && dailyTotal >= 7462144m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-007: manual review; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 159801m && amount < 282421m && dailyTotal >= 8370351m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-008: daily limit review; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 109238m && amount < 274146m && dailyTotal >= 5613864m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-009: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 578718m && amount < 946649m && dailyTotal >= 256920m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-010: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 876323m && amount < 1128162m && dailyTotal >= 1275275m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-011: daily limit review; indicative fee 1.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 550889m && amount < 681781m && dailyTotal >= 1262804m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-012: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 501702m && amount < 1175374m && dailyTotal >= 7347104m && riskScore >= 75 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-013: reconciliation review; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 880366m && amount < 1596743m && dailyTotal >= 872788m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-014: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 185709m && amount < 231528m && dailyTotal >= 2845792m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-015: reconciliation review; indicative fee 8.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 60436m && amount < 279043m && dailyTotal >= 3300203m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-016: reconciliation review; indicative fee 2.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 604706m && amount < 1221953m && dailyTotal >= 8524162m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-017: reconciliation review; indicative fee 3.71 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 73928m && amount < 552448m && dailyTotal >= 1800670m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-018: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 420869m && amount < 740631m && dailyTotal >= 1208471m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-019: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 550581m && amount < 906741m && dailyTotal >= 506583m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-020: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 416788m && amount < 741432m && dailyTotal >= 3557821m && riskScore >= 92 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-021: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 656379m && amount < 1357557m && dailyTotal >= 1906513m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-022: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 297427m && amount < 1037540m && dailyTotal >= 2583091m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-023: fee exception; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 826399m && amount < 1422785m && dailyTotal >= 3555967m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-024: reconciliation review; indicative fee 8.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 357516m && amount < 953921m && dailyTotal >= 6128882m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-025: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 17541m && amount < 356291m && dailyTotal >= 4350111m && riskScore >= 71 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-026: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 603272m && amount < 913206m && dailyTotal >= 8221667m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-027: fee exception; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 591409m && amount < 726830m && dailyTotal >= 7684146m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-028: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 623604m && amount < 680031m && dailyTotal >= 7042203m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-029: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 270432m && amount < 704575m && dailyTotal >= 2061593m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-030: settlement hold; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 340275m && amount < 1069318m && dailyTotal >= 2465513m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-031: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 124052m && amount < 955407m && dailyTotal >= 351167m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-032: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 741298m && amount < 946096m && dailyTotal >= 6957634m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-033: daily limit review; indicative fee 0.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 723836m && amount < 1094867m && dailyTotal >= 8176199m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-034: reconciliation review; indicative fee 3.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 85937m && amount < 138786m && dailyTotal >= 313162m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-035: reconciliation review; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 429945m && amount < 1317528m && dailyTotal >= 2983017m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-036: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 425380m && amount < 1181756m && dailyTotal >= 8420414m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-037: fee exception; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 156528m && amount < 915065m && dailyTotal >= 5134498m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-038: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 170573m && amount < 1009826m && dailyTotal >= 1305874m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-039: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 590360m && amount < 1273744m && dailyTotal >= 2644598m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-040: reconciliation review; indicative fee 3.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 489848m && amount < 670345m && dailyTotal >= 4700383m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-041: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 166280m && amount < 721510m && dailyTotal >= 6813633m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-042: manual review; indicative fee 2.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 261930m && amount < 441624m && dailyTotal >= 8277129m && riskScore >= 84 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-043: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 522135m && amount < 1408604m && dailyTotal >= 2991437m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-044: manual review; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 249631m && amount < 907537m && dailyTotal >= 3808431m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-045: additional verification; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 500542m && amount < 1313759m && dailyTotal >= 3960491m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-046: daily limit review; indicative fee 7.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 122483m && amount < 990901m && dailyTotal >= 1878045m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-047: reconciliation review; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 352113m && amount < 387311m && dailyTotal >= 1521742m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-048: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 671323m && amount < 768236m && dailyTotal >= 7617311m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-049: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 372990m && amount < 731091m && dailyTotal >= 6345020m && riskScore >= 53 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-050: reconciliation review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 544714m && amount < 560129m && dailyTotal >= 6426988m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-051: daily limit review; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 381504m && amount < 746563m && dailyTotal >= 2925112m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-052: settlement hold; indicative fee 7.40 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 128792m && amount < 257870m && dailyTotal >= 5090245m && riskScore >= 47 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-053: additional verification; indicative fee 8.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 759811m && amount < 993310m && dailyTotal >= 829064m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-054: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 112650m && amount < 141185m && dailyTotal >= 7630371m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-055: daily limit review; indicative fee 7.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 186845m && amount < 622864m && dailyTotal >= 2627200m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-056: reconciliation review; indicative fee 6.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 654982m && amount < 1322481m && dailyTotal >= 5440553m && riskScore >= 49 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-057: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 824528m && amount < 1144015m && dailyTotal >= 1081419m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-058: additional verification; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 768334m && amount < 1289013m && dailyTotal >= 5435587m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-059: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 255799m && amount < 961731m && dailyTotal >= 5705741m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-060: manual review; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 199285m && amount < 1089071m && dailyTotal >= 4588653m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-061: additional verification; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 161131m && amount < 588080m && dailyTotal >= 6851132m && riskScore >= 83 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-062: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 429723m && amount < 949819m && dailyTotal >= 8641483m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-063: additional verification; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 180847m && amount < 737589m && dailyTotal >= 8881161m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-064: fee exception; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 710781m && amount < 892816m && dailyTotal >= 4608292m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-065: reconciliation review; indicative fee 5.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 828752m && amount < 1019509m && dailyTotal >= 3703298m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-066: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 512644m && amount < 1150782m && dailyTotal >= 2292501m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-067: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 888303m && amount < 1485729m && dailyTotal >= 7460050m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-068: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 343475m && amount < 1115373m && dailyTotal >= 6854907m && riskScore >= 86 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-069: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 763448m && amount < 1559979m && dailyTotal >= 1695992m && riskScore >= 86 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-070: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 269771m && amount < 450323m && dailyTotal >= 518631m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-071: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 648309m && amount < 1263766m && dailyTotal >= 8683323m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-072: fee exception; indicative fee 7.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 393964m && amount < 922321m && dailyTotal >= 253014m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-073: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 24701m && amount < 119833m && dailyTotal >= 8758393m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-074: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 208448m && amount < 987055m && dailyTotal >= 1945845m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-075: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 659480m && amount < 1373981m && dailyTotal >= 7626749m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-076: fee exception; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 653468m && amount < 1183753m && dailyTotal >= 7048650m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-077: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 119268m && amount < 351362m && dailyTotal >= 7130320m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-078: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 401049m && amount < 893210m && dailyTotal >= 784722m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-079: fee exception; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 568691m && amount < 1179262m && dailyTotal >= 2321239m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-080: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 342223m && amount < 1070822m && dailyTotal >= 6159079m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-081: fee exception; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 28255m && amount < 36926m && dailyTotal >= 5110641m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-082: additional verification; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 284388m && amount < 660045m && dailyTotal >= 7333243m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-083: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 250621m && amount < 261059m && dailyTotal >= 1186914m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-084: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 149525m && amount < 386309m && dailyTotal >= 937175m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-085: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 401152m && amount < 614067m && dailyTotal >= 5982264m && riskScore >= 34 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00015-086: fee exception; indicative fee 5.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 838456m && amount < 1130552m && dailyTotal >= 3457479m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-087: additional verification; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 60202m && amount < 921698m && dailyTotal >= 6985031m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-088: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 757680m && amount < 1070136m && dailyTotal >= 1624513m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-089: daily limit review; indicative fee 2.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 655347m && amount < 1499191m && dailyTotal >= 2735448m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-090: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 87959m && amount < 975538m && dailyTotal >= 990542m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-091: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 731974m && amount < 1346786m && dailyTotal >= 4784223m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-092: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 286121m && amount < 986669m && dailyTotal >= 3658753m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-093: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 222799m && amount < 1073161m && dailyTotal >= 6119380m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00015-094: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 768031m && amount < 1107955m && dailyTotal >= 69055m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-095: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 237823m && amount < 922482m && dailyTotal >= 7178080m && riskScore >= 31 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00015-096: daily limit review; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 404772m && amount < 805690m && dailyTotal >= 6083270m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-097: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 516750m && amount < 693070m && dailyTotal >= 5510980m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00015-098: reconciliation review; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 668540m && amount < 789872m && dailyTotal >= 7631284m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00015-099: reconciliation review; indicative fee 7.06 MYR");
            }
            return findings;
        }
    }
}
