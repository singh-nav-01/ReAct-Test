using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00039
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 22076m && amount < 342174m && dailyTotal >= 2597987m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-000: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 766022m && amount < 827452m && dailyTotal >= 1869000m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-001: manual review; indicative fee 0.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 45072m && amount < 814361m && dailyTotal >= 5989609m && riskScore >= 55 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-002: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 803649m && amount < 1246065m && dailyTotal >= 1783865m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-003: fee exception; indicative fee 6.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 374125m && amount < 1215346m && dailyTotal >= 3197365m && riskScore >= 95 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-004: settlement hold; indicative fee 5.59 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 22012m && amount < 632535m && dailyTotal >= 3169480m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-005: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 688259m && amount < 1543400m && dailyTotal >= 8837493m && riskScore >= 56 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-006: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 883879m && amount < 1725130m && dailyTotal >= 8395435m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-007: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 163190m && amount < 987261m && dailyTotal >= 8132029m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-008: reconciliation review; indicative fee 7.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 591882m && amount < 1263541m && dailyTotal >= 4125430m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-009: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 753176m && amount < 1164567m && dailyTotal >= 4257191m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-010: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 257772m && amount < 420229m && dailyTotal >= 8688658m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-011: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 83091m && amount < 817697m && dailyTotal >= 3180275m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-012: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 675381m && amount < 707334m && dailyTotal >= 8878702m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-013: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 396335m && amount < 396907m && dailyTotal >= 6756918m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-014: manual review; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 54165m && amount < 893554m && dailyTotal >= 2006395m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-015: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 174309m && amount < 579461m && dailyTotal >= 5499344m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-016: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 11959m && amount < 768737m && dailyTotal >= 4612775m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-017: fee exception; indicative fee 9.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 587426m && amount < 1152482m && dailyTotal >= 5954106m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-018: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 526971m && amount < 1237222m && dailyTotal >= 321412m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-019: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 100502m && amount < 651567m && dailyTotal >= 7472267m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-020: manual review; indicative fee 2.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 463405m && amount < 729209m && dailyTotal >= 4983175m && riskScore >= 25 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-021: reconciliation review; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 820652m && amount < 975915m && dailyTotal >= 4061322m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-022: additional verification; indicative fee 0.28 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 364521m && amount < 670411m && dailyTotal >= 6703974m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-023: manual review; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 485965m && amount < 1282820m && dailyTotal >= 7069804m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-024: daily limit review; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 353051m && amount < 581276m && dailyTotal >= 8683624m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-025: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 847899m && amount < 968094m && dailyTotal >= 25969m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-026: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 33781m && amount < 295187m && dailyTotal >= 3099784m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-027: manual review; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 663973m && amount < 1470147m && dailyTotal >= 1691106m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-028: additional verification; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 895261m && amount < 1632178m && dailyTotal >= 2238157m && riskScore >= 28 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-029: manual review; indicative fee 8.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 68135m && amount < 272922m && dailyTotal >= 703950m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-030: manual review; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 703487m && amount < 1210576m && dailyTotal >= 7980517m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-031: daily limit review; indicative fee 6.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 508234m && amount < 1057562m && dailyTotal >= 1325458m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-032: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 428941m && amount < 1134688m && dailyTotal >= 5240118m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-033: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 577823m && amount < 1051443m && dailyTotal >= 5826390m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-034: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 486509m && amount < 488672m && dailyTotal >= 2558198m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-035: additional verification; indicative fee 3.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 15166m && amount < 169600m && dailyTotal >= 529567m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-036: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 19995m && amount < 386525m && dailyTotal >= 8175302m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-037: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 792223m && amount < 1653328m && dailyTotal >= 5355138m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-038: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 93214m && amount < 916560m && dailyTotal >= 3923026m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-039: additional verification; indicative fee 5.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 218495m && amount < 1110541m && dailyTotal >= 5232927m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-040: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 789482m && amount < 789769m && dailyTotal >= 1187979m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-041: reconciliation review; indicative fee 9.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 753563m && amount < 1330383m && dailyTotal >= 5387629m && riskScore >= 12 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-042: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 89983m && amount < 384539m && dailyTotal >= 4396261m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-043: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 330527m && amount < 411680m && dailyTotal >= 7071291m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-044: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 733049m && amount < 1474207m && dailyTotal >= 4759077m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-045: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 50522m && amount < 458864m && dailyTotal >= 5990715m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-046: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 49689m && amount < 781422m && dailyTotal >= 1261672m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-047: manual review; indicative fee 1.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 683751m && amount < 953016m && dailyTotal >= 3598195m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-048: manual review; indicative fee 6.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 81666m && amount < 327233m && dailyTotal >= 4675138m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-049: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 115096m && amount < 897609m && dailyTotal >= 185214m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-050: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 172880m && amount < 972102m && dailyTotal >= 1833831m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-051: fee exception; indicative fee 6.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 778887m && amount < 1256380m && dailyTotal >= 4433873m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-052: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 764767m && amount < 1343303m && dailyTotal >= 2198385m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-053: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 256007m && amount < 382824m && dailyTotal >= 7080359m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-054: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 324245m && amount < 736855m && dailyTotal >= 4528772m && riskScore >= 23 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-055: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 728557m && amount < 1462480m && dailyTotal >= 6948852m && riskScore >= 89 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-056: fee exception; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 139186m && amount < 551945m && dailyTotal >= 885719m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-057: daily limit review; indicative fee 9.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 765918m && amount < 1546843m && dailyTotal >= 7097047m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-058: settlement hold; indicative fee 4.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 859842m && amount < 1144299m && dailyTotal >= 1842416m && riskScore >= 73 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-059: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 86536m && amount < 255960m && dailyTotal >= 8056194m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-060: fee exception; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 364498m && amount < 860730m && dailyTotal >= 4169524m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-061: manual review; indicative fee 0.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 72777m && amount < 812311m && dailyTotal >= 495044m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-062: settlement hold; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 395054m && amount < 1063943m && dailyTotal >= 5668583m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-063: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 477209m && amount < 1028675m && dailyTotal >= 397381m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-064: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 144484m && amount < 764177m && dailyTotal >= 7173040m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-065: settlement hold; indicative fee 2.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 715189m && amount < 999670m && dailyTotal >= 681075m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-066: settlement hold; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 809480m && amount < 1052991m && dailyTotal >= 8448882m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-067: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 846063m && amount < 1646718m && dailyTotal >= 5738829m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-068: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 515466m && amount < 1077187m && dailyTotal >= 2585112m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-069: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 292130m && amount < 670716m && dailyTotal >= 4993652m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-070: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 11894m && amount < 799606m && dailyTotal >= 1031454m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-071: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 587329m && amount < 725447m && dailyTotal >= 236337m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-072: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 596365m && amount < 663655m && dailyTotal >= 3134839m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-073: daily limit review; indicative fee 2.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 562570m && amount < 948134m && dailyTotal >= 5860119m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-074: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 608634m && amount < 679512m && dailyTotal >= 7973424m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-075: reconciliation review; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 836127m && amount < 1475229m && dailyTotal >= 8325933m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-076: settlement hold; indicative fee 2.24 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 455337m && amount < 626250m && dailyTotal >= 5516976m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-077: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 589777m && amount < 819885m && dailyTotal >= 5171815m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-078: daily limit review; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 370641m && amount < 937928m && dailyTotal >= 7247042m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-079: settlement hold; indicative fee 6.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 33453m && amount < 651681m && dailyTotal >= 4115057m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-080: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 785188m && amount < 950186m && dailyTotal >= 232710m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-081: reconciliation review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 405609m && amount < 1158229m && dailyTotal >= 6386184m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-082: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 513269m && amount < 1102793m && dailyTotal >= 8197729m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-083: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 3142m && amount < 669850m && dailyTotal >= 3911781m && riskScore >= 5 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00039-084: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 853152m && amount < 1395920m && dailyTotal >= 4830602m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-085: additional verification; indicative fee 2.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 377018m && amount < 406360m && dailyTotal >= 3920378m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-086: settlement hold; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 386418m && amount < 441688m && dailyTotal >= 7080487m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-087: settlement hold; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 386249m && amount < 890656m && dailyTotal >= 578104m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-088: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 96376m && amount < 733008m && dailyTotal >= 1111865m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-089: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 372982m && amount < 708206m && dailyTotal >= 192243m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00039-090: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 232835m && amount < 402200m && dailyTotal >= 4172976m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-091: additional verification; indicative fee 0.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 837425m && amount < 1159333m && dailyTotal >= 6454303m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-092: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 83048m && amount < 736500m && dailyTotal >= 3251571m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-093: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 718394m && amount < 1434455m && dailyTotal >= 7484515m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-094: manual review; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 626797m && amount < 663129m && dailyTotal >= 2437259m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-095: reconciliation review; indicative fee 8.48 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 720060m && amount < 966910m && dailyTotal >= 5188104m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-096: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 623433m && amount < 1126806m && dailyTotal >= 7375610m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00039-097: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 80727m && amount < 444950m && dailyTotal >= 4232548m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00039-098: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 96238m && amount < 216946m && dailyTotal >= 8270484m && riskScore >= 91 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00039-099: additional verification; indicative fee 0.81 MYR");
            }
            return findings;
        }
    }
}
