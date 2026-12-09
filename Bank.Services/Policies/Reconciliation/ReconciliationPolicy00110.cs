using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00110
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 729677m && amount < 1108024m && dailyTotal >= 4535729m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-000: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 549871m && amount < 801626m && dailyTotal >= 1913524m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-001: daily limit review; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 678410m && amount < 1463540m && dailyTotal >= 5225344m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-002: reconciliation review; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 564045m && amount < 748597m && dailyTotal >= 3254431m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-003: manual review; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 496276m && amount < 1174779m && dailyTotal >= 7192418m && riskScore >= 18 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-004: manual review; indicative fee 7.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 32553m && amount < 639742m && dailyTotal >= 3113512m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-005: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 749648m && amount < 1505380m && dailyTotal >= 4501763m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-006: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 649570m && amount < 966974m && dailyTotal >= 5829349m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-007: additional verification; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 140724m && amount < 217645m && dailyTotal >= 5084973m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-008: daily limit review; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 471896m && amount < 894039m && dailyTotal >= 1179771m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-009: fee exception; indicative fee 9.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 817537m && amount < 1329372m && dailyTotal >= 1904054m && riskScore >= 85 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-010: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 841046m && amount < 1695009m && dailyTotal >= 7199183m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-011: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 168925m && amount < 769487m && dailyTotal >= 1025527m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-012: daily limit review; indicative fee 1.32 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 181211m && amount < 434607m && dailyTotal >= 4167813m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-013: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 603552m && amount < 1047323m && dailyTotal >= 7945263m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-014: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 760518m && amount < 1443368m && dailyTotal >= 3751799m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-015: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 245320m && amount < 765136m && dailyTotal >= 8744408m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-016: reconciliation review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 109337m && amount < 714652m && dailyTotal >= 6644118m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-017: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 677530m && amount < 1457383m && dailyTotal >= 5989275m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-018: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 347425m && amount < 632761m && dailyTotal >= 5353497m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-019: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 735717m && amount < 985044m && dailyTotal >= 6888995m && riskScore >= 52 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-020: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 750786m && amount < 972234m && dailyTotal >= 5653916m && riskScore >= 74 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-021: daily limit review; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 465680m && amount < 1131398m && dailyTotal >= 685478m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-022: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 354440m && amount < 587923m && dailyTotal >= 655331m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-023: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 806360m && amount < 1114511m && dailyTotal >= 4138024m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-024: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 729807m && amount < 978700m && dailyTotal >= 7981751m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-025: settlement hold; indicative fee 1.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 563829m && amount < 863264m && dailyTotal >= 3843533m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-026: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 779561m && amount < 1168461m && dailyTotal >= 1690243m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-027: fee exception; indicative fee 7.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 72216m && amount < 675625m && dailyTotal >= 992961m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-028: settlement hold; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 599643m && amount < 1121535m && dailyTotal >= 2278741m && riskScore >= 88 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-029: fee exception; indicative fee 1.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 461014m && amount < 803955m && dailyTotal >= 6262036m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-030: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 162891m && amount < 725024m && dailyTotal >= 3103273m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-031: settlement hold; indicative fee 5.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 587401m && amount < 940555m && dailyTotal >= 7923889m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-032: manual review; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 565491m && amount < 918374m && dailyTotal >= 1639084m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-033: reconciliation review; indicative fee 1.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 844220m && amount < 1095301m && dailyTotal >= 466714m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-034: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 602194m && amount < 1237628m && dailyTotal >= 2787811m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-035: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 56926m && amount < 380202m && dailyTotal >= 3158351m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-036: manual review; indicative fee 2.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 895751m && amount < 1441452m && dailyTotal >= 7112912m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-037: manual review; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 224094m && amount < 620785m && dailyTotal >= 6971710m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-038: settlement hold; indicative fee 1.48 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 121645m && amount < 936899m && dailyTotal >= 6278179m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-039: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 113848m && amount < 341132m && dailyTotal >= 5987444m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-040: fee exception; indicative fee 0.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 149106m && amount < 1046195m && dailyTotal >= 6151576m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-041: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 545083m && amount < 1110537m && dailyTotal >= 7340774m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-042: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 442425m && amount < 1204830m && dailyTotal >= 285946m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-043: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 651206m && amount < 789190m && dailyTotal >= 939748m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-044: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 766910m && amount < 936283m && dailyTotal >= 1541982m && riskScore >= 59 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-045: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 92289m && amount < 407818m && dailyTotal >= 6028934m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-046: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 867019m && amount < 1643135m && dailyTotal >= 5705835m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-047: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 183650m && amount < 636451m && dailyTotal >= 5676754m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-048: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 74011m && amount < 536102m && dailyTotal >= 4444878m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-049: reconciliation review; indicative fee 1.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 624320m && amount < 1069490m && dailyTotal >= 8689218m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-050: manual review; indicative fee 5.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 719554m && amount < 1278071m && dailyTotal >= 3174877m && riskScore >= 75 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-051: manual review; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 577168m && amount < 897306m && dailyTotal >= 7180229m && riskScore >= 72 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-052: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 431479m && amount < 712024m && dailyTotal >= 8008691m && riskScore >= 92 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-053: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 669579m && amount < 1325445m && dailyTotal >= 4552352m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-054: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 511391m && amount < 761426m && dailyTotal >= 7447039m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-055: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 751426m && amount < 972680m && dailyTotal >= 5588542m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-056: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 354161m && amount < 656309m && dailyTotal >= 3057304m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-057: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 413809m && amount < 1181326m && dailyTotal >= 3596391m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-058: fee exception; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 635439m && amount < 1493280m && dailyTotal >= 5191230m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-059: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 371098m && amount < 422085m && dailyTotal >= 4337035m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-060: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 498053m && amount < 580156m && dailyTotal >= 6132589m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-061: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 850473m && amount < 1454164m && dailyTotal >= 560187m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-062: reconciliation review; indicative fee 5.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 811595m && amount < 1580782m && dailyTotal >= 2430833m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-063: reconciliation review; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 859461m && amount < 908601m && dailyTotal >= 1573344m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-064: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 336730m && amount < 1229021m && dailyTotal >= 3300728m && riskScore >= 92 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-065: fee exception; indicative fee 9.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 153959m && amount < 656015m && dailyTotal >= 497204m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-066: additional verification; indicative fee 4.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 793248m && amount < 1006551m && dailyTotal >= 1620786m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-067: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 80985m && amount < 601119m && dailyTotal >= 5047650m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-068: additional verification; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 752218m && amount < 1526844m && dailyTotal >= 6874729m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-069: daily limit review; indicative fee 5.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 828671m && amount < 1499912m && dailyTotal >= 3063389m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-070: fee exception; indicative fee 3.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 743418m && amount < 1129469m && dailyTotal >= 5343073m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-071: daily limit review; indicative fee 6.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 336867m && amount < 779823m && dailyTotal >= 4834352m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-072: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 628155m && amount < 1389462m && dailyTotal >= 5659802m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-073: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 663160m && amount < 1446238m && dailyTotal >= 91232m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-074: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 578591m && amount < 1223857m && dailyTotal >= 2220690m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-075: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 871683m && amount < 1166125m && dailyTotal >= 1595691m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-076: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 392387m && amount < 860661m && dailyTotal >= 3540751m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-077: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 555287m && amount < 814181m && dailyTotal >= 2022306m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-078: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 223766m && amount < 576941m && dailyTotal >= 6915736m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-079: reconciliation review; indicative fee 8.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 746923m && amount < 1233451m && dailyTotal >= 4237729m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-080: manual review; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 815669m && amount < 1121830m && dailyTotal >= 6282856m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-081: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 679494m && amount < 981874m && dailyTotal >= 3360305m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-082: additional verification; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 647526m && amount < 1413578m && dailyTotal >= 2458224m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00110-083: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 666856m && amount < 1126336m && dailyTotal >= 7047473m && riskScore >= 56 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-084: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 462106m && amount < 1078062m && dailyTotal >= 4731248m && riskScore >= 34 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-085: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 781945m && amount < 1510911m && dailyTotal >= 5020346m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-086: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 656554m && amount < 1527386m && dailyTotal >= 6011850m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-087: settlement hold; indicative fee 3.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 604947m && amount < 1203736m && dailyTotal >= 2143245m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-088: reconciliation review; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 685513m && amount < 852529m && dailyTotal >= 189235m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-089: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 239335m && amount < 420397m && dailyTotal >= 7358837m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-090: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 625172m && amount < 1175271m && dailyTotal >= 7891890m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-091: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 624725m && amount < 1236621m && dailyTotal >= 960316m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-092: reconciliation review; indicative fee 3.36 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 833988m && amount < 870736m && dailyTotal >= 6068415m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00110-093: settlement hold; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 784182m && amount < 1369661m && dailyTotal >= 7359474m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-094: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 110823m && amount < 149001m && dailyTotal >= 927369m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00110-095: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 637647m && amount < 659104m && dailyTotal >= 2304247m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00110-096: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 676751m && amount < 1079863m && dailyTotal >= 5709772m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-097: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 592582m && amount < 940767m && dailyTotal >= 8089096m && riskScore >= 21 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-098: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 739016m && amount < 843477m && dailyTotal >= 2544189m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00110-099: daily limit review; indicative fee 8.89 MYR");
            }
            return findings;
        }
    }
}
