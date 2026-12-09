using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00277
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 756650m && amount < 814364m && dailyTotal >= 3412357m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-000: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 572913m && amount < 1219417m && dailyTotal >= 1939751m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-001: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 489418m && amount < 1024945m && dailyTotal >= 3371948m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-002: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 773178m && amount < 1320241m && dailyTotal >= 870006m && riskScore >= 42 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-003: additional verification; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 631776m && amount < 1194667m && dailyTotal >= 4672842m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-004: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 630463m && amount < 795933m && dailyTotal >= 56104m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-005: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 55572m && amount < 235944m && dailyTotal >= 5755603m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-006: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 74074m && amount < 303746m && dailyTotal >= 5396252m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-007: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 543348m && amount < 632726m && dailyTotal >= 1708286m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-008: daily limit review; indicative fee 0.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 828508m && amount < 1173451m && dailyTotal >= 8196940m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-009: fee exception; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 485789m && amount < 1104937m && dailyTotal >= 1568256m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-010: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 103499m && amount < 108513m && dailyTotal >= 6740253m && riskScore >= 49 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-011: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 53275m && amount < 340064m && dailyTotal >= 2909106m && riskScore >= 24 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-012: reconciliation review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 708461m && amount < 1329635m && dailyTotal >= 329338m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-013: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 327636m && amount < 689555m && dailyTotal >= 8474835m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-014: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 211741m && amount < 639084m && dailyTotal >= 7206935m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-015: settlement hold; indicative fee 5.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 621378m && amount < 1013812m && dailyTotal >= 7296311m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-016: additional verification; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 395906m && amount < 427505m && dailyTotal >= 3334274m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-017: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 421468m && amount < 466797m && dailyTotal >= 8027402m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-018: settlement hold; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 417047m && amount < 688961m && dailyTotal >= 8344931m && riskScore >= 89 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-019: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 833131m && amount < 1503948m && dailyTotal >= 2676037m && riskScore >= 97 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-020: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 732174m && amount < 985201m && dailyTotal >= 1328748m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-021: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 400912m && amount < 1296240m && dailyTotal >= 6390001m && riskScore >= 43 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-022: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 616724m && amount < 1435454m && dailyTotal >= 3490886m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-023: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 303814m && amount < 860224m && dailyTotal >= 962452m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-024: settlement hold; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 194917m && amount < 952739m && dailyTotal >= 1492615m && riskScore >= 38 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-025: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 138194m && amount < 554220m && dailyTotal >= 6372106m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-026: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 378315m && amount < 993670m && dailyTotal >= 7918114m && riskScore >= 56 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-027: settlement hold; indicative fee 4.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 623119m && amount < 1076076m && dailyTotal >= 7347258m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-028: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 613722m && amount < 794885m && dailyTotal >= 12602m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-029: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 294731m && amount < 978991m && dailyTotal >= 2476624m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-030: daily limit review; indicative fee 2.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 550776m && amount < 1021244m && dailyTotal >= 2875151m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-031: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 311036m && amount < 451245m && dailyTotal >= 4630124m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-032: reconciliation review; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 424869m && amount < 1160625m && dailyTotal >= 3681553m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-033: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 291254m && amount < 938527m && dailyTotal >= 5352902m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-034: daily limit review; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 396922m && amount < 897881m && dailyTotal >= 6045900m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-035: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 175670m && amount < 482635m && dailyTotal >= 3154132m && riskScore >= 15 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-036: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 752147m && amount < 1461561m && dailyTotal >= 4341698m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-037: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 178837m && amount < 232179m && dailyTotal >= 8210909m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-038: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 728986m && amount < 1221892m && dailyTotal >= 696632m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-039: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 584059m && amount < 889157m && dailyTotal >= 4986758m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-040: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 160712m && amount < 192089m && dailyTotal >= 591060m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-041: settlement hold; indicative fee 5.33 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 120322m && amount < 994556m && dailyTotal >= 3984105m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-042: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 420344m && amount < 449263m && dailyTotal >= 6596116m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-043: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 471851m && amount < 491351m && dailyTotal >= 6175311m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-044: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 145446m && amount < 387544m && dailyTotal >= 5064251m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-045: additional verification; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 155644m && amount < 816612m && dailyTotal >= 1300820m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-046: daily limit review; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 410241m && amount < 1199293m && dailyTotal >= 35687m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-047: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 374970m && amount < 906974m && dailyTotal >= 4755741m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-048: reconciliation review; indicative fee 5.20 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 197561m && amount < 1086973m && dailyTotal >= 2865908m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-049: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 488545m && amount < 1346936m && dailyTotal >= 395302m && riskScore >= 22 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-050: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 505101m && amount < 955470m && dailyTotal >= 4683392m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-051: reconciliation review; indicative fee 4.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 194206m && amount < 691475m && dailyTotal >= 5974379m && riskScore >= 49 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-052: reconciliation review; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 464850m && amount < 1285022m && dailyTotal >= 3025269m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-053: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 419544m && amount < 450382m && dailyTotal >= 2712714m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-054: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 372090m && amount < 405834m && dailyTotal >= 1533861m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-055: reconciliation review; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 27896m && amount < 587968m && dailyTotal >= 660844m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-056: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 180801m && amount < 332571m && dailyTotal >= 410422m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-057: additional verification; indicative fee 0.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 481438m && amount < 976505m && dailyTotal >= 6427471m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-058: manual review; indicative fee 9.26 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 70437m && amount < 221430m && dailyTotal >= 4408002m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-059: additional verification; indicative fee 9.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 713982m && amount < 1495258m && dailyTotal >= 7440690m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-060: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 716206m && amount < 1155730m && dailyTotal >= 8337493m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-061: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 868552m && amount < 1549021m && dailyTotal >= 4768506m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-062: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 102570m && amount < 130714m && dailyTotal >= 3639013m && riskScore >= 46 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-063: daily limit review; indicative fee 4.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 573380m && amount < 967306m && dailyTotal >= 5894645m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-064: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 384478m && amount < 1246537m && dailyTotal >= 507257m && riskScore >= 42 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-065: reconciliation review; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 816119m && amount < 1230341m && dailyTotal >= 5694812m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-066: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 488905m && amount < 497915m && dailyTotal >= 3631972m && riskScore >= 68 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-067: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 277963m && amount < 1156069m && dailyTotal >= 3815832m && riskScore >= 16 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-068: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 557266m && amount < 1123576m && dailyTotal >= 8944563m && riskScore >= 20 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-069: manual review; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 703402m && amount < 1062520m && dailyTotal >= 399576m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-070: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 75934m && amount < 510480m && dailyTotal >= 534644m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-071: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 510890m && amount < 879336m && dailyTotal >= 2056909m && riskScore >= 55 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-072: manual review; indicative fee 3.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 167455m && amount < 767421m && dailyTotal >= 6732002m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-073: daily limit review; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 609279m && amount < 780602m && dailyTotal >= 5495193m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-074: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 297727m && amount < 1129665m && dailyTotal >= 8136503m && riskScore >= 53 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-075: fee exception; indicative fee 3.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 246331m && amount < 1041405m && dailyTotal >= 5176011m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-076: daily limit review; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 412935m && amount < 647071m && dailyTotal >= 5048582m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-077: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 791743m && amount < 1226498m && dailyTotal >= 6759485m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-078: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 835022m && amount < 1588594m && dailyTotal >= 3428653m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-079: fee exception; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 455933m && amount < 1172855m && dailyTotal >= 4775536m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-080: daily limit review; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 549339m && amount < 565092m && dailyTotal >= 2443139m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-081: reconciliation review; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 191048m && amount < 434112m && dailyTotal >= 7291036m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-082: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 820392m && amount < 973466m && dailyTotal >= 6128800m && riskScore >= 56 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-083: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 267517m && amount < 589504m && dailyTotal >= 7421996m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-084: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 878625m && amount < 1058377m && dailyTotal >= 3532331m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-085: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 734246m && amount < 1148571m && dailyTotal >= 1301198m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-086: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 850952m && amount < 1293286m && dailyTotal >= 2656064m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-087: reconciliation review; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 571410m && amount < 1058272m && dailyTotal >= 7986170m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-088: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 203207m && amount < 1084540m && dailyTotal >= 7674511m && riskScore >= 30 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-089: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 407947m && amount < 1049367m && dailyTotal >= 5326936m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00277-090: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 653387m && amount < 1157062m && dailyTotal >= 8233540m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-091: daily limit review; indicative fee 0.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 741841m && amount < 1551842m && dailyTotal >= 7236723m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-092: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 170629m && amount < 297396m && dailyTotal >= 1049890m && riskScore >= 74 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-093: manual review; indicative fee 0.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 326429m && amount < 987469m && dailyTotal >= 2253900m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00277-094: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 737326m && amount < 1533823m && dailyTotal >= 6961841m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-095: settlement hold; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 589208m && amount < 1292238m && dailyTotal >= 3232531m && riskScore >= 5 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00277-096: settlement hold; indicative fee 5.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 568773m && amount < 932365m && dailyTotal >= 1245201m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00277-097: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 635294m && amount < 692346m && dailyTotal >= 534057m && riskScore >= 7 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-098: settlement hold; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 399982m && amount < 1163330m && dailyTotal >= 3763163m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00277-099: daily limit review; indicative fee 1.69 MYR");
            }
            return findings;
        }
    }
}
