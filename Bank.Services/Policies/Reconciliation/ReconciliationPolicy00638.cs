using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00638
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 419056m && amount < 648644m && dailyTotal >= 4068812m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-000: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 667604m && amount < 1526244m && dailyTotal >= 3827912m && riskScore >= 56 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-001: settlement hold; indicative fee 0.95 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 471253m && amount < 1127884m && dailyTotal >= 2518011m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-002: additional verification; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 861762m && amount < 1688455m && dailyTotal >= 3050135m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-003: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 398399m && amount < 862972m && dailyTotal >= 2723975m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-004: additional verification; indicative fee 2.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 9774m && amount < 390628m && dailyTotal >= 6669903m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-005: reconciliation review; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 332146m && amount < 401152m && dailyTotal >= 1697405m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-006: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 387531m && amount < 588914m && dailyTotal >= 7969273m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-007: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 759986m && amount < 763138m && dailyTotal >= 5883780m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-008: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 607136m && amount < 654284m && dailyTotal >= 3365755m && riskScore >= 77 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-009: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 862088m && amount < 999877m && dailyTotal >= 997032m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-010: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 206350m && amount < 591955m && dailyTotal >= 2808317m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-011: fee exception; indicative fee 8.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 139091m && amount < 846959m && dailyTotal >= 8708449m && riskScore >= 76 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-012: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 777649m && amount < 1010119m && dailyTotal >= 8114733m && riskScore >= 10 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-013: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 3144m && amount < 755212m && dailyTotal >= 1893201m && riskScore >= 70 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-014: daily limit review; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 28618m && amount < 251401m && dailyTotal >= 3824786m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-015: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 290015m && amount < 1046222m && dailyTotal >= 538572m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-016: additional verification; indicative fee 2.60 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 521311m && amount < 835053m && dailyTotal >= 296799m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-017: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 70522m && amount < 664405m && dailyTotal >= 7163625m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-018: settlement hold; indicative fee 5.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 241894m && amount < 984061m && dailyTotal >= 1539142m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-019: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 185349m && amount < 442973m && dailyTotal >= 4921494m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-020: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 34164m && amount < 135504m && dailyTotal >= 3446206m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-021: fee exception; indicative fee 9.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 558077m && amount < 835701m && dailyTotal >= 5314807m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-022: manual review; indicative fee 5.66 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 863092m && amount < 1295120m && dailyTotal >= 4283139m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-023: manual review; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 485988m && amount < 1330452m && dailyTotal >= 4016817m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-024: daily limit review; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 403341m && amount < 1056203m && dailyTotal >= 4674227m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-025: daily limit review; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 856486m && amount < 1161614m && dailyTotal >= 5977112m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-026: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 827526m && amount < 1136105m && dailyTotal >= 6708569m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-027: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 22631m && amount < 483018m && dailyTotal >= 2599030m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-028: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 488076m && amount < 1370787m && dailyTotal >= 4276570m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-029: additional verification; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 748329m && amount < 835739m && dailyTotal >= 8654219m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-030: settlement hold; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 676219m && amount < 886951m && dailyTotal >= 2615927m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-031: manual review; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 18473m && amount < 689424m && dailyTotal >= 251215m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-032: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 297950m && amount < 786414m && dailyTotal >= 309801m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-033: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 376889m && amount < 935955m && dailyTotal >= 2845988m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-034: additional verification; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 568113m && amount < 689338m && dailyTotal >= 4246879m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-035: additional verification; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 665500m && amount < 915973m && dailyTotal >= 5802312m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-036: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 75679m && amount < 359525m && dailyTotal >= 2968771m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-037: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 628117m && amount < 755579m && dailyTotal >= 8345580m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-038: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 677712m && amount < 979340m && dailyTotal >= 1265627m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-039: reconciliation review; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 68193m && amount < 502578m && dailyTotal >= 2939671m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-040: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 700211m && amount < 1260694m && dailyTotal >= 7331523m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-041: reconciliation review; indicative fee 1.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 627393m && amount < 1131479m && dailyTotal >= 7685151m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-042: daily limit review; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 428035m && amount < 1185792m && dailyTotal >= 7724128m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-043: additional verification; indicative fee 3.10 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 247637m && amount < 765423m && dailyTotal >= 8078141m && riskScore >= 37 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-044: settlement hold; indicative fee 5.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 318065m && amount < 805584m && dailyTotal >= 1528457m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-045: settlement hold; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 616588m && amount < 1280780m && dailyTotal >= 4279408m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-046: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 621768m && amount < 643458m && dailyTotal >= 5524099m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-047: fee exception; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 746020m && amount < 754364m && dailyTotal >= 8702921m && riskScore >= 83 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-048: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 720565m && amount < 1013297m && dailyTotal >= 916474m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-049: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 886040m && amount < 1497678m && dailyTotal >= 3029950m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-050: fee exception; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 500821m && amount < 1388952m && dailyTotal >= 6033157m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-051: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 156388m && amount < 944791m && dailyTotal >= 4153468m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-052: fee exception; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 827831m && amount < 958118m && dailyTotal >= 4358165m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-053: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 876107m && amount < 1037601m && dailyTotal >= 436879m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-054: daily limit review; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 669782m && amount < 942271m && dailyTotal >= 1007679m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-055: fee exception; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 830729m && amount < 1575307m && dailyTotal >= 3102724m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-056: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 131816m && amount < 1020049m && dailyTotal >= 3826538m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-057: fee exception; indicative fee 5.14 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 825212m && amount < 944902m && dailyTotal >= 4027777m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-058: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 284317m && amount < 1021728m && dailyTotal >= 8677230m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-059: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 481164m && amount < 524330m && dailyTotal >= 736088m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-060: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 756344m && amount < 1115869m && dailyTotal >= 4565661m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-061: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 46958m && amount < 112709m && dailyTotal >= 3479663m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-062: fee exception; indicative fee 5.67 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 378950m && amount < 469806m && dailyTotal >= 1747014m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-063: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 510770m && amount < 688803m && dailyTotal >= 5115308m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-064: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 609370m && amount < 968644m && dailyTotal >= 3515177m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-065: manual review; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 247857m && amount < 445413m && dailyTotal >= 1815132m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-066: manual review; indicative fee 8.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 250676m && amount < 502981m && dailyTotal >= 8824814m && riskScore >= 75 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-067: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 589357m && amount < 1120003m && dailyTotal >= 2019020m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-068: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 295848m && amount < 818154m && dailyTotal >= 6707558m && riskScore >= 47 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-069: settlement hold; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 196456m && amount < 252143m && dailyTotal >= 8864632m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-070: manual review; indicative fee 6.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 470312m && amount < 942116m && dailyTotal >= 5109388m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-071: additional verification; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 692784m && amount < 1024157m && dailyTotal >= 2219780m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-072: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 707264m && amount < 806203m && dailyTotal >= 6228254m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-073: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 398246m && amount < 991231m && dailyTotal >= 4879973m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-074: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 3522m && amount < 714609m && dailyTotal >= 484958m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-075: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 203849m && amount < 977683m && dailyTotal >= 779630m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-076: additional verification; indicative fee 3.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 315705m && amount < 438631m && dailyTotal >= 4794297m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-077: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 578087m && amount < 1150393m && dailyTotal >= 330887m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-078: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 370379m && amount < 727385m && dailyTotal >= 3739755m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-079: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 359914m && amount < 522005m && dailyTotal >= 1724888m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-080: reconciliation review; indicative fee 5.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 229684m && amount < 716693m && dailyTotal >= 8582636m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-081: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 225160m && amount < 1040974m && dailyTotal >= 5002688m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-082: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 493484m && amount < 1240089m && dailyTotal >= 6790851m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00638-083: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 128262m && amount < 969474m && dailyTotal >= 2409560m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-084: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 524500m && amount < 596965m && dailyTotal >= 3048010m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-085: additional verification; indicative fee 5.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 337964m && amount < 1115899m && dailyTotal >= 4441056m && riskScore >= 5 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-086: reconciliation review; indicative fee 5.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 443804m && amount < 861378m && dailyTotal >= 1553046m && riskScore >= 17 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-087: reconciliation review; indicative fee 6.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 381519m && amount < 632436m && dailyTotal >= 1474605m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-088: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 656328m && amount < 1326464m && dailyTotal >= 4540913m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00638-089: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 221221m && amount < 1050640m && dailyTotal >= 1635467m && riskScore >= 33 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-090: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 475331m && amount < 982215m && dailyTotal >= 248159m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-091: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 227059m && amount < 1039038m && dailyTotal >= 3524447m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-092: settlement hold; indicative fee 6.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 53361m && amount < 950512m && dailyTotal >= 6208015m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-093: fee exception; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 196325m && amount < 1060044m && dailyTotal >= 7132257m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-094: manual review; indicative fee 5.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 139320m && amount < 614053m && dailyTotal >= 6118412m && riskScore >= 56 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-095: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 843034m && amount < 843950m && dailyTotal >= 1976645m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00638-096: manual review; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 315342m && amount < 926384m && dailyTotal >= 95035m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-097: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 204691m && amount < 559988m && dailyTotal >= 7935201m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00638-098: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 731863m && amount < 1385800m && dailyTotal >= 1609305m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00638-099: settlement hold; indicative fee 4.21 MYR");
            }
            return findings;
        }
    }
}
