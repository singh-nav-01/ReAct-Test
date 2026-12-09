using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00389
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 622086m && amount < 907722m && dailyTotal >= 1508142m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-000: reconciliation review; indicative fee 9.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 778535m && amount < 1204597m && dailyTotal >= 5354976m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-001: reconciliation review; indicative fee 0.90 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 253567m && amount < 804601m && dailyTotal >= 4816055m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-002: daily limit review; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 604804m && amount < 1059080m && dailyTotal >= 3364752m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-003: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 295701m && amount < 791749m && dailyTotal >= 3833585m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-004: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 337506m && amount < 472353m && dailyTotal >= 3157153m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-005: daily limit review; indicative fee 5.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 530388m && amount < 1175274m && dailyTotal >= 1825402m && riskScore >= 4 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-006: reconciliation review; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 606320m && amount < 1118954m && dailyTotal >= 5178419m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-007: settlement hold; indicative fee 3.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 122687m && amount < 731050m && dailyTotal >= 6833543m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-008: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 44690m && amount < 854740m && dailyTotal >= 4266859m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-009: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 390361m && amount < 525532m && dailyTotal >= 1158242m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-010: fee exception; indicative fee 6.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 690753m && amount < 1191024m && dailyTotal >= 2323718m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-011: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 13411m && amount < 712459m && dailyTotal >= 7231627m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-012: manual review; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 854847m && amount < 1738957m && dailyTotal >= 8822073m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-013: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 711038m && amount < 846370m && dailyTotal >= 965517m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-014: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 556222m && amount < 1264544m && dailyTotal >= 3740187m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-015: daily limit review; indicative fee 1.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 706976m && amount < 1033110m && dailyTotal >= 6781705m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-016: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 363824m && amount < 745522m && dailyTotal >= 8689277m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-017: fee exception; indicative fee 8.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 779757m && amount < 808543m && dailyTotal >= 8897705m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-018: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 691409m && amount < 863995m && dailyTotal >= 1557944m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-019: reconciliation review; indicative fee 2.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 718753m && amount < 931311m && dailyTotal >= 6064331m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-020: settlement hold; indicative fee 0.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 263093m && amount < 1091324m && dailyTotal >= 1810657m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-021: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 48597m && amount < 474776m && dailyTotal >= 4135710m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-022: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 471572m && amount < 825138m && dailyTotal >= 500720m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-023: daily limit review; indicative fee 0.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 231733m && amount < 391029m && dailyTotal >= 6694945m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-024: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 437862m && amount < 471055m && dailyTotal >= 6783899m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-025: settlement hold; indicative fee 4.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 371324m && amount < 1011570m && dailyTotal >= 3993017m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-026: additional verification; indicative fee 0.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 721246m && amount < 735312m && dailyTotal >= 3284777m && riskScore >= 76 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-027: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 777009m && amount < 1405851m && dailyTotal >= 1216853m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-028: fee exception; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 223971m && amount < 318008m && dailyTotal >= 5540056m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-029: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 551346m && amount < 958044m && dailyTotal >= 6310542m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-030: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 524967m && amount < 671994m && dailyTotal >= 3666061m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-031: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 240849m && amount < 655994m && dailyTotal >= 2876540m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-032: daily limit review; indicative fee 8.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 349571m && amount < 866230m && dailyTotal >= 7828517m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-033: fee exception; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 878519m && amount < 1769739m && dailyTotal >= 8094653m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-034: fee exception; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 588717m && amount < 1130577m && dailyTotal >= 2712667m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-035: settlement hold; indicative fee 0.15 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 93858m && amount < 526245m && dailyTotal >= 7955995m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-036: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 42218m && amount < 666989m && dailyTotal >= 5512673m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-037: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 39621m && amount < 798382m && dailyTotal >= 8174545m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-038: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 721329m && amount < 888546m && dailyTotal >= 5164653m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-039: settlement hold; indicative fee 0.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 47028m && amount < 898219m && dailyTotal >= 247656m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-040: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 740954m && amount < 1248013m && dailyTotal >= 5413330m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-041: fee exception; indicative fee 5.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 76380m && amount < 797800m && dailyTotal >= 6210830m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-042: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 107299m && amount < 749038m && dailyTotal >= 7015902m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-043: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 360236m && amount < 1097614m && dailyTotal >= 8795469m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-044: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 108825m && amount < 766063m && dailyTotal >= 171469m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-045: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 641823m && amount < 1226241m && dailyTotal >= 5540728m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-046: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 137750m && amount < 256287m && dailyTotal >= 7611661m && riskScore >= 77 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-047: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 179411m && amount < 182146m && dailyTotal >= 6409376m && riskScore >= 72 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-048: settlement hold; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 289803m && amount < 1024686m && dailyTotal >= 4173687m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-049: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 740911m && amount < 767988m && dailyTotal >= 1673300m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-050: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 671706m && amount < 1310280m && dailyTotal >= 8347976m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-051: fee exception; indicative fee 4.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 651751m && amount < 1195473m && dailyTotal >= 5482360m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-052: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 488313m && amount < 1297386m && dailyTotal >= 5648809m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-053: fee exception; indicative fee 6.84 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 219287m && amount < 1002408m && dailyTotal >= 3551510m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-054: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 596849m && amount < 656050m && dailyTotal >= 6429296m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-055: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 177099m && amount < 213536m && dailyTotal >= 6178838m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-056: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 173315m && amount < 260348m && dailyTotal >= 3055152m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-057: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 154322m && amount < 840561m && dailyTotal >= 3068705m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-058: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 188996m && amount < 576984m && dailyTotal >= 6823263m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-059: settlement hold; indicative fee 5.80 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 386330m && amount < 714816m && dailyTotal >= 5666702m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-060: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 405958m && amount < 1013303m && dailyTotal >= 3984677m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-061: reconciliation review; indicative fee 3.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 348467m && amount < 1141502m && dailyTotal >= 1879933m && riskScore >= 59 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-062: additional verification; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 38135m && amount < 322773m && dailyTotal >= 2907605m && riskScore >= 9 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-063: additional verification; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 68941m && amount < 563512m && dailyTotal >= 3855858m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-064: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 376354m && amount < 754871m && dailyTotal >= 1991406m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-065: reconciliation review; indicative fee 9.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 491736m && amount < 839408m && dailyTotal >= 7633884m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-066: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 347126m && amount < 349144m && dailyTotal >= 8501552m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-067: manual review; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 4141m && amount < 40234m && dailyTotal >= 7958535m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-068: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 392763m && amount < 792769m && dailyTotal >= 4845788m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-069: settlement hold; indicative fee 2.37 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 222962m && amount < 465161m && dailyTotal >= 5798958m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-070: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 98059m && amount < 361317m && dailyTotal >= 4422409m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-071: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 366172m && amount < 577967m && dailyTotal >= 8137387m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-072: fee exception; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 445044m && amount < 594572m && dailyTotal >= 5239686m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-073: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 576086m && amount < 600340m && dailyTotal >= 8567255m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-074: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 837922m && amount < 1408921m && dailyTotal >= 5538735m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-075: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 621050m && amount < 790496m && dailyTotal >= 4865784m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-076: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 768677m && amount < 790346m && dailyTotal >= 4842965m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-077: settlement hold; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 880897m && amount < 1652299m && dailyTotal >= 750734m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-078: fee exception; indicative fee 6.69 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 81583m && amount < 730024m && dailyTotal >= 2103581m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-079: fee exception; indicative fee 9.39 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 732844m && amount < 956924m && dailyTotal >= 6201220m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-080: fee exception; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 755688m && amount < 1516178m && dailyTotal >= 75526m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-081: daily limit review; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 281636m && amount < 634184m && dailyTotal >= 2818041m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-082: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 9583m && amount < 72995m && dailyTotal >= 7977575m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-083: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 104685m && amount < 861165m && dailyTotal >= 6043447m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-084: fee exception; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 670046m && amount < 988519m && dailyTotal >= 6341030m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-085: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 818317m && amount < 1060669m && dailyTotal >= 5073920m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-086: manual review; indicative fee 7.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 288237m && amount < 705815m && dailyTotal >= 7350830m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-087: daily limit review; indicative fee 8.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 655945m && amount < 1324358m && dailyTotal >= 2337725m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-088: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 874417m && amount < 1515954m && dailyTotal >= 1965515m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-089: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 208562m && amount < 881519m && dailyTotal >= 596462m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-090: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 512121m && amount < 749738m && dailyTotal >= 5381956m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00389-091: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 402464m && amount < 854104m && dailyTotal >= 8497999m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-092: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 153926m && amount < 270894m && dailyTotal >= 213394m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00389-093: additional verification; indicative fee 3.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 837395m && amount < 1080109m && dailyTotal >= 5797868m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-094: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 659103m && amount < 1454570m && dailyTotal >= 7199203m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-095: fee exception; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 354095m && amount < 844868m && dailyTotal >= 8627989m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-096: fee exception; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 259870m && amount < 922991m && dailyTotal >= 7721351m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00389-097: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 532999m && amount < 814379m && dailyTotal >= 6416026m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00389-098: manual review; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 149489m && amount < 864897m && dailyTotal >= 6620268m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00389-099: settlement hold; indicative fee 4.07 MYR");
            }
            return findings;
        }
    }
}
