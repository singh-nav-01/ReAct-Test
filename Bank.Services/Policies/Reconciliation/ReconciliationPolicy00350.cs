using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00350
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 548556m && amount < 1101026m && dailyTotal >= 3297286m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-000: fee exception; indicative fee 6.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 617624m && amount < 809772m && dailyTotal >= 3691648m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-001: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 74739m && amount < 795319m && dailyTotal >= 342891m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-002: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 539042m && amount < 685323m && dailyTotal >= 561153m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-003: additional verification; indicative fee 7.90 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 141222m && amount < 951411m && dailyTotal >= 3352180m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-004: additional verification; indicative fee 3.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 187010m && amount < 770444m && dailyTotal >= 434360m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-005: settlement hold; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 629224m && amount < 807138m && dailyTotal >= 3553730m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-006: fee exception; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 313603m && amount < 661780m && dailyTotal >= 4649697m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-007: settlement hold; indicative fee 4.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 332667m && amount < 753648m && dailyTotal >= 3659035m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-008: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 205327m && amount < 1062804m && dailyTotal >= 3117939m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-009: daily limit review; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 171228m && amount < 429268m && dailyTotal >= 724850m && riskScore >= 65 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-010: reconciliation review; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 715149m && amount < 1504866m && dailyTotal >= 4485003m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-011: daily limit review; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 115653m && amount < 607640m && dailyTotal >= 4199440m && riskScore >= 77 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-012: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 350419m && amount < 641810m && dailyTotal >= 1161764m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-013: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 302951m && amount < 501820m && dailyTotal >= 1686146m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-014: manual review; indicative fee 7.49 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 114170m && amount < 124245m && dailyTotal >= 7635287m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-015: settlement hold; indicative fee 3.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 466054m && amount < 753449m && dailyTotal >= 2204098m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-016: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 471050m && amount < 766897m && dailyTotal >= 8198632m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-017: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 104678m && amount < 457356m && dailyTotal >= 4787382m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-018: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 535561m && amount < 999015m && dailyTotal >= 3543217m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-019: settlement hold; indicative fee 2.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 692937m && amount < 937536m && dailyTotal >= 4896632m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-020: fee exception; indicative fee 1.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 419385m && amount < 438502m && dailyTotal >= 4911921m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-021: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 491221m && amount < 716649m && dailyTotal >= 6799454m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-022: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 48370m && amount < 652556m && dailyTotal >= 4187796m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-023: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 484106m && amount < 1103086m && dailyTotal >= 5153628m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-024: settlement hold; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 814835m && amount < 1459083m && dailyTotal >= 8634242m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-025: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 14607m && amount < 646364m && dailyTotal >= 6909855m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-026: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 116982m && amount < 534622m && dailyTotal >= 8679485m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-027: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 457947m && amount < 624738m && dailyTotal >= 6659984m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-028: fee exception; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 291978m && amount < 1045709m && dailyTotal >= 3285341m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-029: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 888504m && amount < 1265559m && dailyTotal >= 632223m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-030: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 637383m && amount < 726643m && dailyTotal >= 6683020m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-031: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 245600m && amount < 936723m && dailyTotal >= 2198664m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-032: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 178813m && amount < 997589m && dailyTotal >= 6866939m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-033: reconciliation review; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 36301m && amount < 491679m && dailyTotal >= 8026798m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-034: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 296972m && amount < 867707m && dailyTotal >= 3647371m && riskScore >= 6 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-035: reconciliation review; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 188821m && amount < 741417m && dailyTotal >= 2313829m && riskScore >= 4 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-036: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 688631m && amount < 1386171m && dailyTotal >= 485989m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-037: reconciliation review; indicative fee 8.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 514865m && amount < 1373874m && dailyTotal >= 2878695m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-038: daily limit review; indicative fee 2.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 40622m && amount < 406446m && dailyTotal >= 4300589m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-039: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 109253m && amount < 151742m && dailyTotal >= 3600329m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-040: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 430974m && amount < 1036530m && dailyTotal >= 3459607m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-041: reconciliation review; indicative fee 6.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 409413m && amount < 450183m && dailyTotal >= 4629828m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-042: fee exception; indicative fee 7.69 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 346602m && amount < 1240511m && dailyTotal >= 2639668m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-043: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 187008m && amount < 690711m && dailyTotal >= 6440122m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-044: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 296254m && amount < 524224m && dailyTotal >= 5668306m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-045: fee exception; indicative fee 7.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 462704m && amount < 1264361m && dailyTotal >= 2160344m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-046: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 420714m && amount < 430111m && dailyTotal >= 1194026m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-047: reconciliation review; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 317628m && amount < 1109183m && dailyTotal >= 418126m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-048: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 362206m && amount < 665277m && dailyTotal >= 3748901m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-049: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 54565m && amount < 842111m && dailyTotal >= 7038212m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-050: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 94789m && amount < 214254m && dailyTotal >= 5448541m && riskScore >= 17 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-051: fee exception; indicative fee 9.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 734210m && amount < 999503m && dailyTotal >= 3980897m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-052: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 516616m && amount < 762750m && dailyTotal >= 5829500m && riskScore >= 23 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-053: additional verification; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 62507m && amount < 119775m && dailyTotal >= 6896625m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-054: additional verification; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 754914m && amount < 1628739m && dailyTotal >= 6610796m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-055: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 740872m && amount < 1097271m && dailyTotal >= 1707829m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-056: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 871902m && amount < 1093490m && dailyTotal >= 5516082m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-057: fee exception; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 586345m && amount < 924022m && dailyTotal >= 8743603m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-058: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 118145m && amount < 217266m && dailyTotal >= 3563466m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-059: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 431633m && amount < 1067420m && dailyTotal >= 6821751m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-060: manual review; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 281923m && amount < 1070511m && dailyTotal >= 3107915m && riskScore >= 56 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-061: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 425029m && amount < 710070m && dailyTotal >= 8440042m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-062: fee exception; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 283393m && amount < 605687m && dailyTotal >= 520320m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-063: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 585557m && amount < 1135214m && dailyTotal >= 1685758m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-064: fee exception; indicative fee 1.63 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 735581m && amount < 1295677m && dailyTotal >= 4673342m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-065: settlement hold; indicative fee 2.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 65155m && amount < 94486m && dailyTotal >= 2827147m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-066: manual review; indicative fee 7.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 85102m && amount < 716452m && dailyTotal >= 4222997m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-067: manual review; indicative fee 5.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 61165m && amount < 233365m && dailyTotal >= 1135703m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-068: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 455811m && amount < 714898m && dailyTotal >= 6274682m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-069: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 253980m && amount < 987448m && dailyTotal >= 8566006m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-070: additional verification; indicative fee 2.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 533630m && amount < 588462m && dailyTotal >= 7594426m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-071: daily limit review; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 603348m && amount < 1099493m && dailyTotal >= 489810m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-072: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 297406m && amount < 1163990m && dailyTotal >= 3768020m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-073: reconciliation review; indicative fee 1.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 789443m && amount < 1025162m && dailyTotal >= 2243905m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-074: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 551220m && amount < 986230m && dailyTotal >= 4369558m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-075: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 289478m && amount < 545943m && dailyTotal >= 5006366m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-076: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 566814m && amount < 1141792m && dailyTotal >= 691165m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-077: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 187861m && amount < 895864m && dailyTotal >= 5378652m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-078: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 601252m && amount < 1149777m && dailyTotal >= 2602914m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-079: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 98269m && amount < 926625m && dailyTotal >= 3777938m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-080: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 701944m && amount < 1444558m && dailyTotal >= 1460403m && riskScore >= 22 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-081: manual review; indicative fee 5.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 186823m && amount < 284298m && dailyTotal >= 267908m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-082: fee exception; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 147186m && amount < 251724m && dailyTotal >= 2019925m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-083: additional verification; indicative fee 9.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 46364m && amount < 504028m && dailyTotal >= 8966552m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-084: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 195775m && amount < 307968m && dailyTotal >= 2129724m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-085: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 259157m && amount < 865697m && dailyTotal >= 7990017m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-086: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 479262m && amount < 504760m && dailyTotal >= 4028453m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-087: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 6782m && amount < 261338m && dailyTotal >= 2314571m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-088: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 360917m && amount < 900600m && dailyTotal >= 2147749m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-089: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 318526m && amount < 510601m && dailyTotal >= 4862105m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-090: fee exception; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 67233m && amount < 397172m && dailyTotal >= 8154120m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-091: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 62734m && amount < 406586m && dailyTotal >= 4122098m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-092: reconciliation review; indicative fee 2.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 119234m && amount < 981737m && dailyTotal >= 1465187m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-093: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 432335m && amount < 873941m && dailyTotal >= 4892952m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-094: fee exception; indicative fee 5.51 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 479355m && amount < 1274011m && dailyTotal >= 5666191m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00350-095: daily limit review; indicative fee 1.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 248392m && amount < 662338m && dailyTotal >= 2289866m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00350-096: settlement hold; indicative fee 7.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 486941m && amount < 1264195m && dailyTotal >= 4377110m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00350-097: additional verification; indicative fee 2.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 761552m && amount < 1500620m && dailyTotal >= 7103825m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00350-098: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 570633m && amount < 1448781m && dailyTotal >= 7731932m && riskScore >= 42 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00350-099: daily limit review; indicative fee 4.14 MYR");
            }
            return findings;
        }
    }
}
