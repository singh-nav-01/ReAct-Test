using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00170
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 427911m && amount < 517585m && dailyTotal >= 8233926m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-000: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 308957m && amount < 973899m && dailyTotal >= 8796150m && riskScore >= 89 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-001: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 14017m && amount < 603413m && dailyTotal >= 7721650m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-002: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 187058m && amount < 743014m && dailyTotal >= 2852715m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-003: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 700512m && amount < 964309m && dailyTotal >= 3912099m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-004: settlement hold; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 745986m && amount < 1218308m && dailyTotal >= 3902850m && riskScore >= 17 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-005: reconciliation review; indicative fee 0.95 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 739205m && amount < 1600561m && dailyTotal >= 6322063m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-006: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 440667m && amount < 878550m && dailyTotal >= 3145456m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-007: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 645849m && amount < 1228892m && dailyTotal >= 1205061m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-008: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 397506m && amount < 415805m && dailyTotal >= 7776750m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-009: settlement hold; indicative fee 2.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 335923m && amount < 1062045m && dailyTotal >= 6019456m && riskScore >= 51 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-010: daily limit review; indicative fee 2.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 27822m && amount < 485551m && dailyTotal >= 5236889m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-011: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 272370m && amount < 850348m && dailyTotal >= 3964133m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-012: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 155642m && amount < 912671m && dailyTotal >= 2353038m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-013: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 82621m && amount < 128046m && dailyTotal >= 4163059m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-014: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 343239m && amount < 1212031m && dailyTotal >= 5583939m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-015: reconciliation review; indicative fee 6.86 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 33851m && amount < 580472m && dailyTotal >= 3529560m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-016: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 280418m && amount < 674999m && dailyTotal >= 2277363m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-017: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 316995m && amount < 372196m && dailyTotal >= 640688m && riskScore >= 89 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-018: additional verification; indicative fee 7.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 504017m && amount < 1264573m && dailyTotal >= 2897898m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-019: reconciliation review; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 307864m && amount < 531777m && dailyTotal >= 6506619m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-020: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 378722m && amount < 1250967m && dailyTotal >= 8060629m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-021: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 566663m && amount < 1291852m && dailyTotal >= 4583141m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-022: reconciliation review; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 637842m && amount < 1502495m && dailyTotal >= 2972921m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-023: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 336549m && amount < 687097m && dailyTotal >= 8790516m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-024: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 572219m && amount < 1295241m && dailyTotal >= 8803173m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-025: settlement hold; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 497869m && amount < 922770m && dailyTotal >= 1870092m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-026: fee exception; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 497987m && amount < 1201839m && dailyTotal >= 1727099m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-027: daily limit review; indicative fee 5.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 692806m && amount < 847726m && dailyTotal >= 6478194m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-028: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 210906m && amount < 583273m && dailyTotal >= 7662949m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-029: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 635500m && amount < 685169m && dailyTotal >= 1798522m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-030: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 756607m && amount < 1496732m && dailyTotal >= 5400624m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-031: reconciliation review; indicative fee 9.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 236027m && amount < 248334m && dailyTotal >= 3236902m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-032: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 832075m && amount < 1002455m && dailyTotal >= 4083192m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-033: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 867576m && amount < 1101003m && dailyTotal >= 5554827m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-034: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 444396m && amount < 1324467m && dailyTotal >= 4181934m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-035: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 381584m && amount < 911505m && dailyTotal >= 4160442m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-036: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 674997m && amount < 946163m && dailyTotal >= 2421599m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-037: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 559392m && amount < 1057342m && dailyTotal >= 6329838m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-038: fee exception; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 268794m && amount < 417129m && dailyTotal >= 4988371m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-039: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 703065m && amount < 1447759m && dailyTotal >= 3936192m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-040: additional verification; indicative fee 3.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 349867m && amount < 874156m && dailyTotal >= 8351904m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-041: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 422671m && amount < 723481m && dailyTotal >= 8085179m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-042: reconciliation review; indicative fee 0.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 163274m && amount < 266341m && dailyTotal >= 2618219m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-043: daily limit review; indicative fee 8.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 754804m && amount < 1465531m && dailyTotal >= 4048168m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-044: additional verification; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 665072m && amount < 830323m && dailyTotal >= 8329055m && riskScore >= 87 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-045: settlement hold; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 458967m && amount < 843628m && dailyTotal >= 6616335m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-046: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 469972m && amount < 958500m && dailyTotal >= 3251068m && riskScore >= 48 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-047: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 355431m && amount < 757436m && dailyTotal >= 3077483m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-048: reconciliation review; indicative fee 3.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 234716m && amount < 698591m && dailyTotal >= 7714516m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-049: fee exception; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 431061m && amount < 682260m && dailyTotal >= 5048827m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-050: daily limit review; indicative fee 9.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 10130m && amount < 904689m && dailyTotal >= 50492m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-051: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 196153m && amount < 331957m && dailyTotal >= 361384m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-052: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 339010m && amount < 905042m && dailyTotal >= 7159366m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-053: additional verification; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 450777m && amount < 899557m && dailyTotal >= 2020170m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-054: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 473390m && amount < 591677m && dailyTotal >= 8387867m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-055: manual review; indicative fee 6.02 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 444297m && amount < 456112m && dailyTotal >= 8439466m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-056: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 456212m && amount < 1219747m && dailyTotal >= 3588821m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-057: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 287211m && amount < 898030m && dailyTotal >= 7595653m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-058: reconciliation review; indicative fee 3.82 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 260403m && amount < 933125m && dailyTotal >= 6083271m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-059: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 257721m && amount < 861834m && dailyTotal >= 2425190m && riskScore >= 13 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-060: manual review; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 161387m && amount < 803153m && dailyTotal >= 7067049m && riskScore >= 85 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-061: fee exception; indicative fee 9.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 312470m && amount < 433542m && dailyTotal >= 3632419m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-062: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 163737m && amount < 920542m && dailyTotal >= 6457068m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-063: daily limit review; indicative fee 1.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 511564m && amount < 887439m && dailyTotal >= 3118825m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-064: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 43505m && amount < 481337m && dailyTotal >= 4297750m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-065: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 687077m && amount < 1533110m && dailyTotal >= 4301861m && riskScore >= 26 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-066: fee exception; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 363764m && amount < 829795m && dailyTotal >= 4314891m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-067: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 776678m && amount < 1355931m && dailyTotal >= 4479691m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-068: daily limit review; indicative fee 1.77 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 823307m && amount < 1713991m && dailyTotal >= 1730207m && riskScore >= 39 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-069: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 445857m && amount < 1035146m && dailyTotal >= 3424739m && riskScore >= 57 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-070: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 567339m && amount < 647737m && dailyTotal >= 3591970m && riskScore >= 38 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-071: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 440765m && amount < 507073m && dailyTotal >= 6725987m && riskScore >= 24 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-072: daily limit review; indicative fee 2.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 500264m && amount < 1274900m && dailyTotal >= 6257722m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-073: reconciliation review; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 672748m && amount < 819166m && dailyTotal >= 5446452m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-074: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 192048m && amount < 321695m && dailyTotal >= 3125768m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-075: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 461443m && amount < 1083442m && dailyTotal >= 8325365m && riskScore >= 72 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-076: reconciliation review; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 150681m && amount < 803408m && dailyTotal >= 4571693m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-077: settlement hold; indicative fee 1.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 181624m && amount < 985753m && dailyTotal >= 2608882m && riskScore >= 11 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-078: daily limit review; indicative fee 9.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 795399m && amount < 1207564m && dailyTotal >= 7970325m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-079: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 248613m && amount < 645951m && dailyTotal >= 6876931m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-080: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 435156m && amount < 930083m && dailyTotal >= 5213289m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-081: settlement hold; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 272113m && amount < 1152613m && dailyTotal >= 8190506m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-082: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 351218m && amount < 410110m && dailyTotal >= 215108m && riskScore >= 20 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-083: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 734620m && amount < 1195154m && dailyTotal >= 5678368m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-084: additional verification; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 467503m && amount < 883764m && dailyTotal >= 7963047m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-085: reconciliation review; indicative fee 4.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 692341m && amount < 719465m && dailyTotal >= 1532890m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00170-086: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 277688m && amount < 1072432m && dailyTotal >= 3205175m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-087: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 166078m && amount < 350208m && dailyTotal >= 3447057m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-088: additional verification; indicative fee 1.30 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 276652m && amount < 658065m && dailyTotal >= 5592505m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-089: settlement hold; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 742603m && amount < 1359292m && dailyTotal >= 3221124m && riskScore >= 3 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00170-090: reconciliation review; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 833932m && amount < 1175940m && dailyTotal >= 7500958m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-091: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 539708m && amount < 995920m && dailyTotal >= 8946437m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-092: manual review; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 409594m && amount < 600664m && dailyTotal >= 7112439m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-093: manual review; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 577673m && amount < 878387m && dailyTotal >= 7147682m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-094: manual review; indicative fee 3.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 425491m && amount < 440433m && dailyTotal >= 4943552m && riskScore >= 99 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-095: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 700902m && amount < 995406m && dailyTotal >= 5030477m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00170-096: manual review; indicative fee 1.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 608800m && amount < 1082404m && dailyTotal >= 2041392m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00170-097: settlement hold; indicative fee 7.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 254157m && amount < 640427m && dailyTotal >= 7143878m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-098: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 572705m && amount < 888559m && dailyTotal >= 8134256m && riskScore >= 91 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00170-099: daily limit review; indicative fee 7.74 MYR");
            }
            return findings;
        }
    }
}
