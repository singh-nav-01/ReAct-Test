using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00470
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 786633m && amount < 1440684m && dailyTotal >= 1360102m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-000: fee exception; indicative fee 2.49 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 37492m && amount < 265166m && dailyTotal >= 4784344m && riskScore >= 33 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-001: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 43452m && amount < 928174m && dailyTotal >= 3081161m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-002: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 551549m && amount < 848339m && dailyTotal >= 3972316m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-003: reconciliation review; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 424307m && amount < 673534m && dailyTotal >= 4144088m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-004: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 162552m && amount < 769801m && dailyTotal >= 815521m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-005: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 172561m && amount < 714967m && dailyTotal >= 3014021m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-006: manual review; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 167572m && amount < 332113m && dailyTotal >= 4788307m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-007: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 675126m && amount < 1069646m && dailyTotal >= 993803m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-008: reconciliation review; indicative fee 6.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 10448m && amount < 562074m && dailyTotal >= 3194132m && riskScore >= 42 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-009: fee exception; indicative fee 0.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 50955m && amount < 555905m && dailyTotal >= 1429964m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-010: settlement hold; indicative fee 0.47 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 303085m && amount < 1075485m && dailyTotal >= 6899329m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-011: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 800062m && amount < 1006133m && dailyTotal >= 6702077m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-012: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 119913m && amount < 405149m && dailyTotal >= 4081640m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-013: daily limit review; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 126231m && amount < 580829m && dailyTotal >= 8241347m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-014: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 717385m && amount < 719500m && dailyTotal >= 5844204m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-015: settlement hold; indicative fee 2.41 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 750718m && amount < 1618990m && dailyTotal >= 1889040m && riskScore >= 66 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-016: fee exception; indicative fee 7.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 149719m && amount < 972597m && dailyTotal >= 8992951m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-017: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 387556m && amount < 1091506m && dailyTotal >= 5635114m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-018: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 583805m && amount < 987124m && dailyTotal >= 820483m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-019: additional verification; indicative fee 8.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 148690m && amount < 262688m && dailyTotal >= 5200638m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-020: fee exception; indicative fee 9.39 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 810423m && amount < 1323864m && dailyTotal >= 6871869m && riskScore >= 4 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-021: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 702946m && amount < 1294098m && dailyTotal >= 3190694m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-022: additional verification; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 265483m && amount < 845656m && dailyTotal >= 5286170m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-023: additional verification; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 245773m && amount < 788545m && dailyTotal >= 5790555m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-024: manual review; indicative fee 6.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 282986m && amount < 890920m && dailyTotal >= 3488317m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-025: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 67899m && amount < 88937m && dailyTotal >= 3198517m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-026: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 343659m && amount < 1219734m && dailyTotal >= 4688731m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-027: manual review; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 685657m && amount < 1460785m && dailyTotal >= 8357714m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-028: settlement hold; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 292512m && amount < 770040m && dailyTotal >= 5460607m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-029: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 612989m && amount < 697824m && dailyTotal >= 521666m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-030: additional verification; indicative fee 6.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 338562m && amount < 459137m && dailyTotal >= 4044546m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-031: daily limit review; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 379559m && amount < 1241733m && dailyTotal >= 5717538m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-032: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 146441m && amount < 633942m && dailyTotal >= 5828887m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-033: reconciliation review; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 451713m && amount < 794622m && dailyTotal >= 4679573m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-034: manual review; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 435841m && amount < 630824m && dailyTotal >= 5586338m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-035: fee exception; indicative fee 0.46 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 737830m && amount < 850086m && dailyTotal >= 7557838m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-036: settlement hold; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 772559m && amount < 1494093m && dailyTotal >= 6008683m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-037: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 565950m && amount < 638715m && dailyTotal >= 1539268m && riskScore >= 62 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-038: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 702717m && amount < 1212482m && dailyTotal >= 7694042m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-039: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 260833m && amount < 588419m && dailyTotal >= 2728673m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-040: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 511345m && amount < 1094121m && dailyTotal >= 4943976m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-041: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 545922m && amount < 907272m && dailyTotal >= 82371m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-042: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 829076m && amount < 1510680m && dailyTotal >= 7398857m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-043: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 22472m && amount < 390610m && dailyTotal >= 6125303m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-044: manual review; indicative fee 1.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 130414m && amount < 273328m && dailyTotal >= 5149952m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-045: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 445710m && amount < 1064383m && dailyTotal >= 7928910m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-046: additional verification; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 157063m && amount < 1040791m && dailyTotal >= 5024076m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-047: additional verification; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 160257m && amount < 418057m && dailyTotal >= 6547422m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-048: settlement hold; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 633214m && amount < 1008974m && dailyTotal >= 822862m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-049: reconciliation review; indicative fee 9.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 832874m && amount < 1683435m && dailyTotal >= 6973005m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-050: settlement hold; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 395670m && amount < 414725m && dailyTotal >= 6802665m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-051: additional verification; indicative fee 5.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 747298m && amount < 1458329m && dailyTotal >= 8485324m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-052: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 366626m && amount < 1248671m && dailyTotal >= 7625064m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-053: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 575996m && amount < 658115m && dailyTotal >= 865003m && riskScore >= 15 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-054: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 331175m && amount < 362857m && dailyTotal >= 1464375m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-055: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 819375m && amount < 1113894m && dailyTotal >= 820967m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-056: manual review; indicative fee 5.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 205613m && amount < 788913m && dailyTotal >= 5456859m && riskScore >= 4 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-057: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 416388m && amount < 912634m && dailyTotal >= 6654899m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-058: manual review; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 127414m && amount < 523723m && dailyTotal >= 5264487m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-059: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 221605m && amount < 626641m && dailyTotal >= 7456105m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-060: fee exception; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 612684m && amount < 1434267m && dailyTotal >= 2901250m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-061: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 171542m && amount < 545804m && dailyTotal >= 544933m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-062: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 133905m && amount < 930156m && dailyTotal >= 1270264m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-063: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 684432m && amount < 1171258m && dailyTotal >= 7147741m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-064: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 463820m && amount < 544286m && dailyTotal >= 2734812m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-065: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 518570m && amount < 956772m && dailyTotal >= 2724760m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-066: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 559411m && amount < 645461m && dailyTotal >= 8872865m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-067: settlement hold; indicative fee 5.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 283846m && amount < 920838m && dailyTotal >= 8865064m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-068: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 137730m && amount < 335219m && dailyTotal >= 8941535m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-069: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 158866m && amount < 914745m && dailyTotal >= 8811328m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-070: settlement hold; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 662941m && amount < 1387106m && dailyTotal >= 2518318m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-071: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 742626m && amount < 1246343m && dailyTotal >= 1747651m && riskScore >= 70 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-072: additional verification; indicative fee 6.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 888883m && amount < 1579105m && dailyTotal >= 2429445m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-073: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 763576m && amount < 1245036m && dailyTotal >= 90505m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-074: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 827701m && amount < 1551074m && dailyTotal >= 6429316m && riskScore >= 88 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-075: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 244719m && amount < 933598m && dailyTotal >= 4607325m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-076: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 151920m && amount < 697112m && dailyTotal >= 6850674m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-077: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 329245m && amount < 842871m && dailyTotal >= 6545382m && riskScore >= 44 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-078: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 121499m && amount < 889788m && dailyTotal >= 3584934m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-079: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 579998m && amount < 1454868m && dailyTotal >= 7708524m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00470-080: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 572715m && amount < 1471100m && dailyTotal >= 3579067m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-081: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 872863m && amount < 1426287m && dailyTotal >= 1297148m && riskScore >= 59 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-082: additional verification; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 891654m && amount < 1512230m && dailyTotal >= 527372m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-083: reconciliation review; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 670241m && amount < 748534m && dailyTotal >= 4992304m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-084: reconciliation review; indicative fee 2.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 223988m && amount < 463165m && dailyTotal >= 5057781m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-085: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 890069m && amount < 918255m && dailyTotal >= 4734477m && riskScore >= 14 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-086: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 273641m && amount < 539802m && dailyTotal >= 8654799m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-087: manual review; indicative fee 4.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 250753m && amount < 596758m && dailyTotal >= 7599082m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-088: fee exception; indicative fee 1.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 439601m && amount < 564047m && dailyTotal >= 3066923m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-089: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 627852m && amount < 778376m && dailyTotal >= 4433317m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-090: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 423472m && amount < 493466m && dailyTotal >= 6593363m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-091: reconciliation review; indicative fee 5.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 231686m && amount < 584104m && dailyTotal >= 3241106m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-092: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 14120m && amount < 698756m && dailyTotal >= 2215228m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-093: fee exception; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 403072m && amount < 958433m && dailyTotal >= 7256831m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-094: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 43591m && amount < 181406m && dailyTotal >= 4857806m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-095: settlement hold; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 22873m && amount < 650642m && dailyTotal >= 6985295m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00470-096: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 578987m && amount < 832392m && dailyTotal >= 3905437m && riskScore >= 73 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00470-097: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 585396m && amount < 596926m && dailyTotal >= 541898m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00470-098: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 115913m && amount < 239826m && dailyTotal >= 8003604m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00470-099: manual review; indicative fee 3.90 MYR");
            }
            return findings;
        }
    }
}
