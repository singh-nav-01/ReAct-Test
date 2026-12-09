using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00219
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 530349m && amount < 1123921m && dailyTotal >= 8637268m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-000: fee exception; indicative fee 3.13 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 455455m && amount < 1062141m && dailyTotal >= 6720519m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-001: manual review; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 690016m && amount < 1567030m && dailyTotal >= 3327542m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-002: settlement hold; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 279641m && amount < 314689m && dailyTotal >= 8925989m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-003: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 91542m && amount < 429219m && dailyTotal >= 87217m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-004: additional verification; indicative fee 3.63 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 376537m && amount < 866738m && dailyTotal >= 6669568m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-005: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 846382m && amount < 1545221m && dailyTotal >= 5556594m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-006: daily limit review; indicative fee 7.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 527637m && amount < 1181253m && dailyTotal >= 6158265m && riskScore >= 28 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-007: settlement hold; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 284891m && amount < 845344m && dailyTotal >= 3218831m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-008: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 205005m && amount < 994043m && dailyTotal >= 1234476m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-009: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 436948m && amount < 606597m && dailyTotal >= 7823454m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-010: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 350696m && amount < 1066315m && dailyTotal >= 4086419m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-011: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 326027m && amount < 1117288m && dailyTotal >= 6321769m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-012: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 696708m && amount < 1290626m && dailyTotal >= 3912549m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-013: reconciliation review; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 84283m && amount < 518356m && dailyTotal >= 5727911m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-014: reconciliation review; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 284787m && amount < 1120416m && dailyTotal >= 4200111m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-015: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 898224m && amount < 1441448m && dailyTotal >= 4364782m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-016: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 729418m && amount < 1374812m && dailyTotal >= 4409310m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-017: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 508477m && amount < 777619m && dailyTotal >= 5793927m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-018: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 619312m && amount < 1494580m && dailyTotal >= 1917605m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-019: reconciliation review; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 155354m && amount < 967687m && dailyTotal >= 365927m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-020: fee exception; indicative fee 3.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 789294m && amount < 958070m && dailyTotal >= 4478616m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-021: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 77439m && amount < 459521m && dailyTotal >= 1092293m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-022: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 773614m && amount < 1119406m && dailyTotal >= 4075574m && riskScore >= 49 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-023: settlement hold; indicative fee 1.57 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 175897m && amount < 627749m && dailyTotal >= 8731476m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-024: additional verification; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 523546m && amount < 590758m && dailyTotal >= 7479205m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-025: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 503824m && amount < 600334m && dailyTotal >= 7289236m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-026: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 150877m && amount < 926126m && dailyTotal >= 3141442m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-027: fee exception; indicative fee 3.04 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 138679m && amount < 600935m && dailyTotal >= 8936353m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-028: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 689189m && amount < 835966m && dailyTotal >= 3312042m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-029: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 536046m && amount < 1250352m && dailyTotal >= 2994732m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-030: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 279461m && amount < 548946m && dailyTotal >= 3973902m && riskScore >= 31 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-031: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 272182m && amount < 581600m && dailyTotal >= 7434861m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-032: settlement hold; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 23299m && amount < 923111m && dailyTotal >= 7438375m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-033: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 879345m && amount < 1730627m && dailyTotal >= 4877367m && riskScore >= 27 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-034: additional verification; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 467680m && amount < 1170119m && dailyTotal >= 476185m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-035: daily limit review; indicative fee 2.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 225752m && amount < 644045m && dailyTotal >= 3626462m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-036: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 290503m && amount < 650803m && dailyTotal >= 3098178m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-037: fee exception; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 580038m && amount < 1162188m && dailyTotal >= 678072m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-038: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 269826m && amount < 1159267m && dailyTotal >= 8037533m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-039: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 838630m && amount < 1617293m && dailyTotal >= 2284474m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-040: additional verification; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 311716m && amount < 522330m && dailyTotal >= 7286577m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-041: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 389714m && amount < 491041m && dailyTotal >= 52593m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-042: fee exception; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 720230m && amount < 1481421m && dailyTotal >= 6318264m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-043: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 737997m && amount < 949687m && dailyTotal >= 1599674m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-044: manual review; indicative fee 6.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 91687m && amount < 207943m && dailyTotal >= 2596682m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-045: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 131629m && amount < 897683m && dailyTotal >= 4101271m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-046: reconciliation review; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 57150m && amount < 619194m && dailyTotal >= 4133852m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-047: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 100359m && amount < 379791m && dailyTotal >= 2548676m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-048: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 14732m && amount < 159691m && dailyTotal >= 7830975m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-049: settlement hold; indicative fee 7.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 460422m && amount < 796312m && dailyTotal >= 2464902m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-050: reconciliation review; indicative fee 3.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 300863m && amount < 772913m && dailyTotal >= 3226566m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-051: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 851991m && amount < 1294595m && dailyTotal >= 7814747m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-052: fee exception; indicative fee 6.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 687051m && amount < 832080m && dailyTotal >= 6206215m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-053: settlement hold; indicative fee 9.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 512488m && amount < 643663m && dailyTotal >= 2737830m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-054: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 526212m && amount < 1112736m && dailyTotal >= 5479098m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-055: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 678683m && amount < 1571631m && dailyTotal >= 872171m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-056: settlement hold; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 143556m && amount < 922982m && dailyTotal >= 777434m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-057: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 342889m && amount < 766399m && dailyTotal >= 451222m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-058: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 496007m && amount < 1377685m && dailyTotal >= 3664754m && riskScore >= 13 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-059: daily limit review; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 826040m && amount < 898483m && dailyTotal >= 2880305m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-060: settlement hold; indicative fee 7.32 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 809172m && amount < 1320512m && dailyTotal >= 8352025m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-061: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 811197m && amount < 1537333m && dailyTotal >= 5308326m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-062: additional verification; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 164240m && amount < 386421m && dailyTotal >= 6459139m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-063: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 416771m && amount < 703522m && dailyTotal >= 5930273m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-064: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 644283m && amount < 1004211m && dailyTotal >= 568337m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-065: manual review; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 284419m && amount < 725388m && dailyTotal >= 6702588m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-066: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 846869m && amount < 1152038m && dailyTotal >= 2424760m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-067: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 5866m && amount < 898461m && dailyTotal >= 4696772m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-068: settlement hold; indicative fee 0.47 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 805938m && amount < 1532407m && dailyTotal >= 6880148m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-069: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 156903m && amount < 778018m && dailyTotal >= 6651951m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-070: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 288226m && amount < 950176m && dailyTotal >= 3236879m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-071: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 240384m && amount < 308238m && dailyTotal >= 7558126m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-072: settlement hold; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 47509m && amount < 515615m && dailyTotal >= 7654234m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-073: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 504844m && amount < 1113911m && dailyTotal >= 3437665m && riskScore >= 71 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-074: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 217177m && amount < 316472m && dailyTotal >= 6607187m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-075: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 694104m && amount < 1098696m && dailyTotal >= 3464649m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-076: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 668483m && amount < 1285421m && dailyTotal >= 8154498m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-077: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 714189m && amount < 1154908m && dailyTotal >= 8425315m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-078: reconciliation review; indicative fee 0.44 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 143223m && amount < 410686m && dailyTotal >= 4055105m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-079: settlement hold; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 816293m && amount < 1632739m && dailyTotal >= 6160093m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-080: additional verification; indicative fee 7.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 54622m && amount < 688081m && dailyTotal >= 6773094m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-081: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 399021m && amount < 516460m && dailyTotal >= 3637895m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-082: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 406482m && amount < 587717m && dailyTotal >= 1547901m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-083: additional verification; indicative fee 5.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 508019m && amount < 1232733m && dailyTotal >= 1799742m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-084: fee exception; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 513884m && amount < 856769m && dailyTotal >= 5966133m && riskScore >= 16 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-085: additional verification; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 534302m && amount < 729382m && dailyTotal >= 5128271m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-086: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 305602m && amount < 844933m && dailyTotal >= 3741619m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00219-087: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 340896m && amount < 806461m && dailyTotal >= 743091m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-088: settlement hold; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 554259m && amount < 1189436m && dailyTotal >= 8858058m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-089: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 336707m && amount < 1010092m && dailyTotal >= 2109898m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-090: additional verification; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 789301m && amount < 1516952m && dailyTotal >= 3447369m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00219-091: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 772977m && amount < 852709m && dailyTotal >= 791945m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-092: settlement hold; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 336152m && amount < 1115427m && dailyTotal >= 5734077m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00219-093: fee exception; indicative fee 5.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 10820m && amount < 84072m && dailyTotal >= 1984080m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-094: manual review; indicative fee 6.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 333784m && amount < 923004m && dailyTotal >= 5474531m && riskScore >= 61 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-095: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 814937m && amount < 1253657m && dailyTotal >= 2754452m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-096: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 237283m && amount < 267839m && dailyTotal >= 1117815m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-097: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 173564m && amount < 391071m && dailyTotal >= 5483556m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00219-098: manual review; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 813665m && amount < 1079271m && dailyTotal >= 8839525m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00219-099: fee exception; indicative fee 1.15 MYR");
            }
            return findings;
        }
    }
}
